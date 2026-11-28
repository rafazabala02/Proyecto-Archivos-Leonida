using System;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;

namespace Proyecto_Archivos_Leonida.Estructuras
{
    public class AudioPlayer
    {
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string comando, StringBuilder retorno,
                                                int tamanoRetorno, IntPtr hwndCallback);

        private const string Alias = "audioLeonida";

        private SoundPlayer soundPlayer;   // para WAV
        private MemoryStream wavStream;
        private string archivoTemporal;    // para MP3
        private bool reproduciendo;

        public void ReproducirBucle(string audioBase64)
        {
            Detener();
            if (string.IsNullOrEmpty(audioBase64)) return;

            byte[] bytes = Convert.FromBase64String(audioBase64);

            bool esWav = bytes.Length > 12 &&
                         bytes[0] == 'R' && bytes[1] == 'I' &&
                         bytes[2] == 'F' && bytes[3] == 'F';

            if (esWav)
            {
                wavStream = new MemoryStream(bytes);
                soundPlayer = new SoundPlayer(wavStream);
                soundPlayer.PlayLooping();
            }
            else
            {
                archivoTemporal = Path.Combine(Path.GetTempPath(),
                                  "leonida_" + Guid.NewGuid().ToString("N") + ".mp3");
                File.WriteAllBytes(archivoTemporal, bytes);

                mciSendString($"open \"{archivoTemporal}\" type mpegvideo alias {Alias}",
                              null, 0, IntPtr.Zero);
                mciSendString($"play {Alias} repeat", null, 0, IntPtr.Zero);
            }

            reproduciendo = true;
        }

        public void Detener()
        {
            if (!reproduciendo) return;

            if (soundPlayer != null)
            {
                soundPlayer.Stop();
                soundPlayer.Dispose();
                soundPlayer = null;
                wavStream?.Dispose();
                wavStream = null;
            }

            if (archivoTemporal != null)
            {
                mciSendString($"stop {Alias}", null, 0, IntPtr.Zero);
                mciSendString($"close {Alias}", null, 0, IntPtr.Zero);
                try { File.Delete(archivoTemporal); } catch { }
                archivoTemporal = null;
            }

            reproduciendo = false;
        }
    }
}