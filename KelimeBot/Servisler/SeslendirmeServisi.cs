using System;
using System.Linq;
using System.Speech.Synthesis;

namespace KelimeBot.Servisler
{
    /// <summary>Windows'un konuşma motoruyla İngilizce metni seslendirir.</summary>
    public class SeslendirmeServisi : IDisposable
    {
        private SpeechSynthesizer _motor;
        private bool _denendi;

        /// <summary>Bilgisayarda İngilizce ses yoksa false döner.</summary>
        public bool Oku(string metin)
        {
            if (!Hazirla()) return false;
            _motor.SpeakAsyncCancelAll();
            _motor.SpeakAsync(metin);
            return true;
        }

        public void Dispose()
        {
            if (_motor != null) _motor.Dispose();
        }

        private bool Hazirla()
        {
            if (_denendi) return _motor != null;
            _denendi = true;
            try
            {
                var motor = new SpeechSynthesizer();
                var ses = motor.GetInstalledVoices()
                    .FirstOrDefault(s => s.Enabled && s.VoiceInfo.Culture.TwoLetterISOLanguageName == "en");
                if (ses == null) { motor.Dispose(); return false; }
                motor.SelectVoice(ses.VoiceInfo.Name);
                motor.Rate = -1;
                _motor = motor;
            }
            catch (Exception) { _motor = null; } // ses aygıtı/konuşma motoru yok: seslendirme kapalı kalır
            return _motor != null;
        }
    }
}
