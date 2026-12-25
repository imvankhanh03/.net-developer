using System;
using System.Collections.Generic;
using System.Text;

namespace lab4_5
{
    internal class MultipleInterface
    {
        public interface IDrivable
        {
            // method declarations
            void Start();
            void Stop();

            // property declaration
            bool Started { get; }
        }
        // define the ISteerable interface 
        public interface ISteerable
        {
            // method declarations
            void TurnLeft();
            void TurnRight();
        }
        // define the IMovable interface (derived from IDrivable and ISteerable)
        public interface IMovable : IDrivable, ISteerable
        {
            // method declarations
            void Accelerate();
            void Brake();
        }
    }
}
