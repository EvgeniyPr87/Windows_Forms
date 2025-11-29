using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Clock
{
    public class Alarm
    {
        public Guid Id { get; private set; }
        public DateTime ResponseTime {get; private set; }
        public bool IsActive { get; set; }
        public bool IsWorkedOut { get; set; }
        public SoundPlayer SoundPlayer { get; private set; }

        public Alarm(DateTime ResponseTime, string soundFilePath)
        {
            Id = Guid.NewGuid();
            ResponseTime = ResponseTime;
            IsActive = true;
            IsWorkedOut = false;

            if (System.IO.File.Exists(soundFilePath))
                SoundPlayer = new SoundPlayer(soundFilePath);
            else
            {
                Console.WriteLine($"Звуковой файл '{soundFilePath}' не найден");
                SoundPlayer = null;
            }
        }

        public bool Trigger()
        {
            if(IsActive && !IsWorkedOut && DateTime.Now>=ResponseTime)
            {
                IsWorkedOut = true;
                IsActive = false;
                return true;
            }
            return false;
        }
        public void StopSound()
        {
            if (SoundPlayer != null)
                SoundPlayer.Stop();
        }
        public override string ToString()
        {
            return $"{ResponseTime.ToString("HH:mm:ss")}-{(IsActive ? "Активен" : "Отключен")}";
        }

    }
}
