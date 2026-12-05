using System;

namespace MobProgramming
{
    internal class SprintPlan
    {
        internal void Change(Developer planChanger)
        {
            if (planChanger.GetType() != typeof(Developer))
                throw new NotImplementedException();
        }
    }
}