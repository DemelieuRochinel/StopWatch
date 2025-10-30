using System;
using System.Threading.Channels;

namespace StopWatch
{
    class Program
    {
        public static void Main(string[] args)
        {
            var stopwatch = new StopWatch1();

            stopwatch.Start();
            Console.WriteLine("Duration "+ stopwatch.Duration);

            stopwatch.Stop();


        }
    }


    public class StopWatch1
    {
        //this two filed will allow the watch to stort and calculate value
        private DateTime _startTime;
        private DateTime _endTime;

        //this will prevent the watch to start twice
        private bool _isRunning;

        public void Start()
        {
            if(_isRunning )
                throw new InvalidOperationException("the watch is already running.");

            _startTime = DateTime.Now;

            for(int i = 0; i < 5; i++)
                Console.WriteLine($"\r Elapsed time: {i} secondes");

            Thread.Sleep(2000);

            _isRunning = true;



        }

        public void Stop()
        {
            if (!_isRunning)
                throw new InvalidOperationException("Stopwatch is not running");
            _endTime = DateTime.Now;
            _isRunning = false;
        }

        public TimeSpan Duration
        {
            get
                { return _endTime - _startTime; }
        }

        
     






    }
}