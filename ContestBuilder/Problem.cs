using System;

namespace ContestBuilder
{
    // كل صف في problems.csv بيتحول لـ object من الكلاس ده
    public class Problem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Topic { get; set; }
        public string Difficulty { get; set; }
        public string Url { get; set; }

        // اللي بيظهر في الـ ListBox
        public override string ToString()
        {
            return Name + "  (" + Topic + ")";
        }
    }
}
