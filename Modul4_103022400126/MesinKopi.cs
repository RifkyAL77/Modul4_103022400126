using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022400126
{
    public class MesinKopi
    {
        public enum State {
            OFF, STANDBY, BREWING, MAINTENANCE 
        }

        public enum Trigger {
            POWER_ON, POWER_OFF, START_BREW, FINISH_BREW, START_MAINTENANCE, FINISH_MAINTENANCE 
        }

        public State currentState = State.OFF;

        public void UbahState(Trigger trigger)
        {
            State nextState = currentState;

            switch (currentState)
            {
                case State.OFF:
                    if (trigger == Trigger.POWER_ON) nextState = State.STANDBY;
                    break;
                case State.STANDBY:
                    if (trigger == Trigger.START_BREW) nextState = State.BREWING;
                    else if (trigger == Trigger.START_MAINTENANCE) nextState = State.MAINTENANCE;
                    else if (trigger == Trigger.POWER_OFF) nextState = State.OFF;
                    break;
                case State.BREWING:
                    if (trigger == Trigger.FINISH_BREW) nextState = State.STANDBY;
                    break;
                case State.MAINTENANCE:
                    if (trigger == Trigger.FINISH_MAINTENANCE) nextState = State.STANDBY;
                    break;
            }

            if (nextState != currentState)
            {
                if (currentState == State.OFF && nextState == State.STANDBY)
                    Console.WriteLine("Mesin Off berubah menjadi Standby");
                else if (currentState == State.STANDBY && nextState == State.BREWING)
                    Console.WriteLine("Mesin Standby berubah menjadi Brewing");
                else if (currentState == State.BREWING && nextState == State.STANDBY)
                    Console.WriteLine("Mesin Brewing berubah menjadi Standby");
                else if (currentState == State.STANDBY && nextState == State.MAINTENANCE)
                    Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
                else if (currentState == State.MAINTENANCE && nextState == State.STANDBY)
                    Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
                else if (currentState == State.STANDBY && nextState == State.OFF)
                    Console.WriteLine("Mesin Standby berubah menjadi Off");

                currentState = nextState;
            }
            else
            {
                Console.WriteLine("Perubahan state tidak valid");
            }
        }
    }
}
