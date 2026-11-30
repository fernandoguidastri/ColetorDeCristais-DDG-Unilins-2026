using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Sintetizador de áudio do projeto: gera os efeitos sonoros e as trilhas como arquivos WAV
/// (16 bits, mono, 22050 Hz) usando apenas ondas senoidal, triangular, quadrada e ruído.
/// Todo o áudio do jogo é de autoria própria, sem arquivos de terceiros.
/// Usado pelo ProjectBuilder (menu Coletor de Cristais > Construir Projeto Completo).
/// </summary>
public static class AudioSynth
{
    public const int Rate = 22050;

    public enum Wave { Sine, Tri, Square, Noise }

    // ------------------------------------------------------------------
    //  Utilidades
    // ------------------------------------------------------------------
    public static float Hz(int midi)
    {
        return 440f * Mathf.Pow(2f, (midi - 69) / 12f);
    }

    static float Osc(Wave wave, double phase)
    {
        double p = phase - Math.Floor(phase);
        switch (wave)
        {
            case Wave.Sine: return (float)Math.Sin(p * 2.0 * Math.PI);
            case Wave.Tri: return (float)(4.0 * Math.Abs(p - 0.5) - 1.0);
            case Wave.Square: return p < 0.5 ? 0.6f : -0.6f;
            default: return 0f;
        }
    }

    static float[] Buffer(float seconds)
    {
        return new float[Mathf.Max(1, (int)(seconds * Rate))];
    }

    /// <summary>
    /// Soma uma nota ao buffer. f0 -> f1 faz uma varredura de frequência; decay controla a queda do volume.
    /// Com wrap = true, o final da nota continua no começo do buffer (loops sem emendas).
    /// </summary>
    static void Tone(float[] buf, float start, float dur, float f0, float f1, float amp,
        Wave wave, float decay, bool wrap = false, float attack = 0.004f)
    {
        int s0 = (int)(start * Rate);
        int n = (int)(dur * Rate);
        double phase = 0.0;
        System.Random rng = new System.Random(s0 + 17);
        float tailSamples = 0.01f * Rate;

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float k = n > 1 ? (float)i / (n - 1) : 0f;
            double f = f0 + (f1 - f0) * k;
            phase += f / Rate;

            float env = Mathf.Min(1f, t / Mathf.Max(0.0001f, attack)) * Mathf.Exp(-decay * t);
            float fadeOut = Mathf.Clamp01((n - i) / tailSamples);
            float v = wave == Wave.Noise ? (float)(rng.NextDouble() * 2.0 - 1.0) : Osc(wave, phase);

            int idx = s0 + i;
            if (idx >= buf.Length)
            {
                if (!wrap) break;
                idx %= buf.Length;
            }
            buf[idx] += v * amp * env * fadeOut;
        }
    }

    static void Note(float[] buf, float start, float dur, int midi, float amp, Wave wave, float decay,
        bool wrap = false, float attack = 0.004f)
    {
        float f = Hz(midi);
        Tone(buf, start, dur, f, f, amp, wave, decay, wrap, attack);
    }

    /// <summary>Normaliza o volume de pico e grava um WAV de 16 bits.</summary>
    static void Save(string path, float[] buf, float peak)
    {
        float max = 0.0001f;
        for (int i = 0; i < buf.Length; i++) max = Mathf.Max(max, Mathf.Abs(buf[i]));
        float gain = peak / max;

        using (FileStream fs = new FileStream(path, FileMode.Create))
        using (BinaryWriter w = new BinaryWriter(fs))
        {
            int dataBytes = buf.Length * 2;
            w.Write(new char[] { 'R', 'I', 'F', 'F' });
            w.Write(36 + dataBytes);
            w.Write(new char[] { 'W', 'A', 'V', 'E' });
            w.Write(new char[] { 'f', 'm', 't', ' ' });
            w.Write(16);                 // tamanho do bloco fmt
            w.Write((short)1);           // PCM
            w.Write((short)1);           // mono
            w.Write(Rate);               // taxa de amostragem
            w.Write(Rate * 2);           // bytes por segundo
            w.Write((short)2);           // bytes por amostra
            w.Write((short)16);          // bits por amostra
            w.Write(new char[] { 'd', 'a', 't', 'a' });
            w.Write(dataBytes);
            for (int i = 0; i < buf.Length; i++)
            {
                int s = Mathf.RoundToInt(buf[i] * gain * 32767f);
                w.Write((short)Mathf.Clamp(s, -32768, 32767));
            }
        }
    }

    // ------------------------------------------------------------------
    //  Efeitos sonoros
    // ------------------------------------------------------------------
    static float[] SfxCollect()
    {
        float[] b = Buffer(0.5f);
        Note(b, 0.00f, 0.18f, 88, 0.6f, Wave.Sine, 9f);   // E6
        Note(b, 0.07f, 0.30f, 95, 0.6f, Wave.Sine, 8f);   // B6
        Note(b, 0.07f, 0.30f, 83, 0.25f, Wave.Tri, 8f);   // B5 (corpo)
        return b;
    }

    static float[] SfxHeal()
    {
        float[] b = Buffer(0.7f);
        Note(b, 0.00f, 0.25f, 72, 0.5f, Wave.Tri, 6f);    // C5
        Note(b, 0.09f, 0.25f, 76, 0.5f, Wave.Tri, 6f);    // E5
        Note(b, 0.18f, 0.40f, 79, 0.5f, Wave.Tri, 5f);    // G5
        Note(b, 0.18f, 0.40f, 84, 0.3f, Wave.Sine, 5f);   // C6
        return b;
    }

    static float[] SfxHurt()
    {
        float[] b = Buffer(0.45f);
        Tone(b, 0f, 0.12f, 1, 1, 0.5f, Wave.Noise, 22f);
        Tone(b, 0f, 0.35f, 220f, 70f, 0.7f, Wave.Square, 7f);
        return b;
    }

    static float[] SfxSpike()
    {
        float[] b = Buffer(0.3f);
        Tone(b, 0f, 0.08f, 1, 1, 0.6f, Wave.Noise, 40f);
        Tone(b, 0f, 0.20f, 140f, 60f, 0.7f, Wave.Sine, 14f);
        return b;
    }

    static float[] SfxAlert()
    {
        float[] b = Buffer(0.5f);
        Note(b, 0.00f, 0.16f, 69, 0.5f, Wave.Square, 3f);   // A4
        Note(b, 0.17f, 0.22f, 76, 0.5f, Wave.Square, 4f);   // E5
        return b;
    }

    static float[] SfxPortalReady()
    {
        float[] b = Buffer(1.3f);
        Tone(b, 0.00f, 0.70f, 300f, 1100f, 0.5f, Wave.Sine, 1.5f, false, 0.05f);
        Note(b, 0.45f, 0.80f, 72, 0.35f, Wave.Tri, 3f);    // C5
        Note(b, 0.45f, 0.80f, 79, 0.30f, Wave.Tri, 3f);    // G5
        Note(b, 0.45f, 0.80f, 84, 0.30f, Wave.Sine, 3f);   // C6
        return b;
    }

    static float[] SfxWin()
    {
        float[] b = Buffer(1.8f);
        int[] notes = { 72, 76, 79, 84 };                     // C5 E5 G5 C6
        for (int i = 0; i < notes.Length; i++)
            Note(b, i * 0.16f, 0.5f, notes[i], 0.45f, Wave.Tri, 4f);
        Note(b, 0.64f, 1.1f, 84, 0.35f, Wave.Sine, 2.5f);
        Note(b, 0.64f, 1.1f, 88, 0.25f, Wave.Sine, 2.5f);
        Note(b, 0.64f, 1.1f, 91, 0.25f, Wave.Sine, 2.5f);
        return b;
    }

    static float[] SfxLose()
    {
        float[] b = Buffer(1.5f);
        int[] notes = { 69, 65, 62, 57 };                     // A4 F4 D4 A3
        for (int i = 0; i < notes.Length; i++)
            Note(b, i * 0.22f, 0.7f, notes[i], 0.5f, Wave.Tri, 3f);
        Note(b, 0.88f, 0.6f, 45, 0.5f, Wave.Sine, 3f);        // A2
        return b;
    }

    static float[] SfxClick()
    {
        float[] b = Buffer(0.12f);
        Note(b, 0f, 0.08f, 84, 0.6f, Wave.Sine, 30f);
        return b;
    }

    static float[] SfxDash()
    {
        // "Vush": ruído curto + varredura descendente.
        float[] b = Buffer(0.3f);
        Tone(b, 0f, 0.22f, 1, 1, 0.45f, Wave.Noise, 14f, false, 0.02f);
        Tone(b, 0f, 0.2f, 900f, 250f, 0.3f, Wave.Sine, 10f, false, 0.01f);
        return b;
    }

    static float[] SfxPulse()
    {
        // Onda de choque: grave descendo + brilho subindo + acorde de cristal.
        float[] b = Buffer(1.0f);
        Tone(b, 0f, 0.5f, 160f, 45f, 0.7f, Wave.Sine, 4f, false, 0.005f);
        Tone(b, 0f, 0.45f, 400f, 1400f, 0.25f, Wave.Tri, 5f, false, 0.01f);
        Tone(b, 0f, 0.12f, 1, 1, 0.3f, Wave.Noise, 25f);
        Note(b, 0.08f, 0.8f, 88, 0.18f, Wave.Sine, 4f);   // E6
        Note(b, 0.08f, 0.8f, 95, 0.14f, Wave.Sine, 4f);   // B6
        return b;
    }

    static float[] SfxCharge()
    {
        float[] b = Buffer(0.45f);
        Note(b, 0.00f, 0.15f, 79, 0.45f, Wave.Tri, 10f);  // G5
        Note(b, 0.08f, 0.30f, 86, 0.45f, Wave.Tri, 8f);   // D6
        Note(b, 0.08f, 0.30f, 91, 0.2f, Wave.Sine, 8f);   // G6
        return b;
    }

    static float[] SfxSuspect()
    {
        // "Hã?": duas notas subindo, curtas e suaves.
        float[] b = Buffer(0.4f);
        Note(b, 0.00f, 0.12f, 62, 0.45f, Wave.Square, 10f);   // D4
        Note(b, 0.12f, 0.20f, 69, 0.45f, Wave.Square, 9f);    // A4
        return b;
    }

    static float[] SfxDoor()
    {
        // Porta de metal descendo: ronco grave + raspado.
        float[] b = Buffer(1.0f);
        Tone(b, 0f, 0.9f, 75f, 50f, 0.6f, Wave.Square, 2.5f, false, 0.05f);
        Tone(b, 0f, 0.8f, 1, 1, 0.25f, Wave.Noise, 3f, false, 0.05f);
        Tone(b, 0.75f, 0.2f, 120f, 40f, 0.6f, Wave.Sine, 12f);   // "tum" no fim
        return b;
    }

    static float[] SfxLever()
    {
        // "Clac-clac" metálico.
        float[] b = Buffer(0.35f);
        Tone(b, 0.00f, 0.05f, 1, 1, 0.5f, Wave.Noise, 60f);
        Tone(b, 0.00f, 0.08f, 520f, 300f, 0.4f, Wave.Square, 30f);
        Tone(b, 0.12f, 0.05f, 1, 1, 0.5f, Wave.Noise, 60f);
        Tone(b, 0.12f, 0.10f, 380f, 200f, 0.45f, Wave.Square, 25f);
        return b;
    }

    static float[] SfxRare()
    {
        // Arpejo "mágico" subindo + brilho longo: algo especial foi encontrado.
        float[] b = Buffer(1.6f);
        int[] notes = { 76, 80, 83, 88, 92, 95 };             // E5 G#5 B5 E6 G#6 B6
        for (int i = 0; i < notes.Length; i++)
            Note(b, i * 0.07f, 0.6f, notes[i], 0.35f, Wave.Sine, 4f);
        Note(b, 0.42f, 1.1f, 100, 0.2f, Wave.Sine, 2.5f);     // E7
        Note(b, 0.42f, 1.1f, 88, 0.25f, Wave.Tri, 2.5f);
        return b;
    }

    static float[] SfxLaserHum()
    {
        // Zumbido elétrico em loop. Todas as frequências fecham ciclos inteiros em 1 s,
        // então o fim emenda com o começo sem estalo (por isso não usa Tone, que tem envelope).
        float[] b = Buffer(1f);
        for (int i = 0; i < b.Length; i++)
        {
            double t = (double)i / Rate;
            double wobble = 1.0 + 0.25 * Math.Sin(2.0 * Math.PI * 6.0 * t);   // tremolo de 6 Hz
            double v = 0.5 * Osc(Wave.Square, 120.0 * t) + 0.35 * Math.Sin(2.0 * Math.PI * 240.0 * t)
                     + 0.15 * Math.Sin(2.0 * Math.PI * 960.0 * t);
            b[i] = (float)(v * wobble);
        }
        return b;
    }

    static float[] SfxGrowl()
    {
        // Rosnado grave com tremor (o caçador acordou).
        float[] b = Buffer(0.8f);
        Tone(b, 0f, 0.7f, 95f, 60f, 0.6f, Wave.Square, 2.5f, false, 0.04f);
        Tone(b, 0f, 0.7f, 1, 1, 0.35f, Wave.Noise, 3f, false, 0.04f);
        for (int i = 0; i < b.Length; i++) b[i] *= 0.6f + 0.4f * Mathf.Sin(i * 2f * Mathf.PI * 18f / Rate);
        return b;
    }

    // ------------------------------------------------------------------
    //  Trilhas (loops sem emendas)
    // ------------------------------------------------------------------
    // Acordes (notas MIDI): Am, F, C, G
    // ------------------------------------------------------------------
    //  Modo Sobrevivência (sons curtos: tocam muitas vezes por segundo)
    // ------------------------------------------------------------------
    static float[] SfxShoot()
    {
        // "Tink" de vidro: nota aguda curta + varredura descendo.
        float[] b = Buffer(0.14f);
        Note(b, 0f, 0.1f, 96, 0.4f, Wave.Sine, 30f);                  // C7
        Tone(b, 0f, 0.08f, 2200f, 1300f, 0.25f, Wave.Tri, 35f);
        return b;
    }

    static float[] SfxEnemyHit()
    {
        // Batida abafada: ruído bem curto + grave caindo.
        float[] b = Buffer(0.1f);
        Tone(b, 0f, 0.05f, 1, 1, 0.35f, Wave.Noise, 50f);
        Tone(b, 0f, 0.08f, 320f, 140f, 0.5f, Wave.Sine, 30f);
        return b;
    }

    static float[] SfxEnemyDie()
    {
        // Estouro de cristal: ruído + varredura grave quadrada + brilho agudo.
        float[] b = Buffer(0.28f);
        Tone(b, 0f, 0.16f, 1, 1, 0.4f, Wave.Noise, 18f);
        Tone(b, 0f, 0.2f, 520f, 90f, 0.3f, Wave.Square, 12f);
        Note(b, 0.02f, 0.15f, 91, 0.15f, Wave.Sine, 20f);             // G6
        return b;
    }

    static float[] SfxGem()
    {
        // Plim curto e agudo (duas notas rápidas).
        float[] b = Buffer(0.14f);
        Note(b, 0f, 0.06f, 100, 0.4f, Wave.Sine, 40f);                 // E7
        Note(b, 0.035f, 0.09f, 105, 0.35f, Wave.Sine, 35f);            // A7
        return b;
    }

    static float[] SfxLevelUp()
    {
        // Arpejo subindo (Dó maior) com um brilho no fim.
        float[] b = Buffer(1.0f);
        int[] notes = { 72, 76, 79, 84 };                              // C5 E5 G5 C6
        for (int i = 0; i < notes.Length; i++)
        {
            Note(b, i * 0.08f, 0.5f, notes[i], 0.45f, Wave.Tri, 5f);
            Note(b, i * 0.08f, 0.5f, notes[i] + 12, 0.15f, Wave.Sine, 6f);
        }
        Note(b, 0.32f, 0.65f, 96, 0.2f, Wave.Sine, 4f);                // C7
        return b;
    }

    static float[] SfxNova()
    {
        // Onda de choque curta: grave descendo + sopro de ruído.
        float[] b = Buffer(0.5f);
        Tone(b, 0f, 0.4f, 200f, 55f, 0.6f, Wave.Sine, 6f, false, 0.005f);
        Tone(b, 0f, 0.15f, 1, 1, 0.25f, Wave.Noise, 20f, false, 0.01f);
        Tone(b, 0f, 0.3f, 600f, 1500f, 0.12f, Wave.Tri, 8f);
        return b;
    }

    static float[] SfxBeam()
    {
        // "Zap": varredura aguda descendo com onda quadrada + corpo senoidal.
        float[] b = Buffer(0.4f);
        Tone(b, 0f, 0.3f, 1900f, 380f, 0.22f, Wave.Square, 8f);
        Tone(b, 0f, 0.35f, 950f, 260f, 0.35f, Wave.Sine, 7f);
        Tone(b, 0f, 0.06f, 1, 1, 0.2f, Wave.Noise, 40f);
        return b;
    }

    static float[] SfxHover()
    {
        // Tique bem curto e suave (mouse sobre um botão).
        float[] b = Buffer(0.08f);
        Note(b, 0f, 0.05f, 91, 0.35f, Wave.Sine, 45f);                 // G6
        return b;
    }

    static readonly int[][] Chords =
    {
        new[] { 57, 60, 64 },   // Am
        new[] { 53, 57, 60 },   // F
        new[] { 60, 64, 67 },   // C
        new[] { 55, 59, 62 }    // G
    };

    static int[] Progression(bool variation)
    {
        // 8 compassos: Am F C G | Am F G Am (ou Am F C G | Am F C G no menu)
        return variation
            ? new[] { 0, 1, 2, 3, 0, 1, 3, 0 }
            : new[] { 0, 1, 2, 3, 0, 1, 2, 3 };
    }

    static float[] MusicGame()
    {
        const int bpm = 108;
        float beat = 60f / bpm;
        int bars = 8;
        float[] b = Buffer(bars * 4 * beat);
        int[] prog = Progression(true);
        int[] arp = { 0, 1, 2, 1, 0, 1, 2, 1 };               // 8 colcheias por compasso

        for (int bar = 0; bar < bars; bar++)
        {
            int[] chord = Chords[prog[bar]];
            float barStart = bar * 4 * beat;

            // Acompanhamento suave (pad)
            for (int c = 0; c < 3; c++)
                Note(b, barStart, 4 * beat, chord[c], 0.05f, Wave.Sine, 0.4f, true, 0.25f);

            // Arpejo em colcheias
            for (int s = 0; s < 8; s++)
                Note(b, barStart + s * beat * 0.5f, beat * 0.6f, chord[arp[s]] + 12, 0.16f, Wave.Tri, 7f, true);

            // Baixo nos tempos 1 e 3
            Note(b, barStart, beat * 1.8f, chord[0] - 24, 0.38f, Wave.Sine, 2.2f, true);
            Note(b, barStart + 2 * beat, beat * 1.8f, chord[0] - 24, 0.32f, Wave.Sine, 2.2f, true);

            // Bumbo em cada tempo e chimbal nos contratempos
            for (int t = 0; t < 4; t++)
            {
                Tone(b, barStart + t * beat, 0.14f, 130f, 48f, 0.34f, Wave.Sine, 14f, true);
                Tone(b, barStart + t * beat + beat * 0.5f, 0.04f, 1, 1, 0.05f, Wave.Noise, 70f, true);
            }
        }
        return b;
    }

    static float[] MusicMenu()
    {
        const int bpm = 72;
        float beat = 60f / bpm;
        int bars = 8;
        float[] b = Buffer(bars * 4 * beat);
        int[] prog = Progression(false);

        for (int bar = 0; bar < bars; bar++)
        {
            int[] chord = Chords[prog[bar]];
            float barStart = bar * 4 * beat;

            // Pad longo
            for (int c = 0; c < 3; c++)
                Note(b, barStart, 4.4f * beat, chord[c], 0.08f, Wave.Sine, 0.3f, true, 0.4f);

            // Notas de "sino" nos tempos (acorde subindo)
            for (int s = 0; s < 4; s++)
                Note(b, barStart + s * beat, beat * 1.6f, chord[s % 3] + 24, 0.16f, Wave.Sine, 3.2f, true);

            // Baixo longo
            Note(b, barStart, beat * 3.8f, chord[0] - 24, 0.34f, Wave.Sine, 0.8f, true, 0.05f);
        }
        return b;
    }

    // ------------------------------------------------------------------
    //  Geração de todos os arquivos
    // ------------------------------------------------------------------
    /// <summary>Gera todos os WAV na pasta indicada (caminho de arquivo do sistema).</summary>
    public static void RenderAll(string directory)
    {
        Directory.CreateDirectory(directory);

        Save(Path.Combine(directory, "Sfx_Collect.wav"), SfxCollect(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Heal.wav"), SfxHeal(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Hurt.wav"), SfxHurt(), 0.9f);
        Save(Path.Combine(directory, "Sfx_Spike.wav"), SfxSpike(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Alert.wav"), SfxAlert(), 0.7f);
        Save(Path.Combine(directory, "Sfx_PortalReady.wav"), SfxPortalReady(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Win.wav"), SfxWin(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Lose.wav"), SfxLose(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Click.wav"), SfxClick(), 0.7f);
        Save(Path.Combine(directory, "Sfx_Dash.wav"), SfxDash(), 0.7f);
        Save(Path.Combine(directory, "Sfx_Pulse.wav"), SfxPulse(), 0.85f);
        Save(Path.Combine(directory, "Sfx_Charge.wav"), SfxCharge(), 0.7f);
        Save(Path.Combine(directory, "Sfx_Suspect.wav"), SfxSuspect(), 0.55f);
        Save(Path.Combine(directory, "Sfx_Door.wav"), SfxDoor(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Lever.wav"), SfxLever(), 0.7f);
        Save(Path.Combine(directory, "Sfx_Rare.wav"), SfxRare(), 0.85f);
        Save(Path.Combine(directory, "Sfx_LaserHum.wav"), SfxLaserHum(), 0.6f);
        Save(Path.Combine(directory, "Sfx_Growl.wav"), SfxGrowl(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Shoot.wav"), SfxShoot(), 0.55f);
        Save(Path.Combine(directory, "Sfx_EnemyHit.wav"), SfxEnemyHit(), 0.6f);
        Save(Path.Combine(directory, "Sfx_EnemyDie.wav"), SfxEnemyDie(), 0.7f);
        Save(Path.Combine(directory, "Sfx_Gem.wav"), SfxGem(), 0.55f);
        Save(Path.Combine(directory, "Sfx_LevelUp.wav"), SfxLevelUp(), 0.8f);
        Save(Path.Combine(directory, "Sfx_Nova.wav"), SfxNova(), 0.75f);
        Save(Path.Combine(directory, "Sfx_Beam.wav"), SfxBeam(), 0.65f);
        Save(Path.Combine(directory, "Sfx_Hover.wav"), SfxHover(), 0.35f);

        Save(Path.Combine(directory, "Music_Game.wav"), MusicGame(), 0.85f);
        Save(Path.Combine(directory, "Music_Menu.wav"), MusicMenu(), 0.85f);
    }
}
