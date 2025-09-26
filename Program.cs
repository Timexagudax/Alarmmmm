using System;   

namespace Alarm
{
    internal class Alarm
    {
        public event Action AlarmRang;

        public void Ring()
        {
            Console.WriteLine("Alarm is ringing!");
            AlarmRang?.Invoke(); // Raise the event (if there are subscribers)
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            Alarm alarm = new Alarm();

            // 👉 Subscribe to the event
            alarm.AlarmRang += () => Console.WriteLine("Wake up!");

            // Trigger the alarm
            alarm.Ring();
        }
    }
}
