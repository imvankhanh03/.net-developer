using System;
using System.Collections.Generic;
using System.Text;
using static lab4_5.MultipleInterface;

namespace lab4_5
{
    public class Car : IMovable
    {
        private bool started = false;

        public void Start()
        {
            Console.WriteLine("car started");
            started = true;
        }

        public void Stop()
        {
            Console.WriteLine("car stopted");
            started = false;
        }

        public bool Started
        {
            get
            {
                return started;
            }
        }
        public void TurnLeft()
        {
            Console.WriteLine("car turning left");
        }
        public void TurnRight()
        {
            Console.WriteLine("car turning right");
        }
        public void Accelerate()
        {
            Console.WriteLine("car accelerating");
        }
        public void Brake()
        {
            Console.WriteLine("car braking");
        }
    }
}
