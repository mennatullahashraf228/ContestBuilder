using System;

namespace ContestBuilder
{
    // مسألة واحدة جوّه الكونتست: الحرف بتاعها ونتيجتها
    public class ContestEntry
    {
        public Problem Problem { get; set; }
        public string Letter { get; set; }
        public int Points { get; set; }       // الدرجة الكاملة
        public int WrongCount { get; set; }   // عدد مرات الـ wrong answer
        public bool Solved { get; set; }      // اتحلت ولا لأ

        public ContestEntry(Problem problem, string letter)
        {
            Problem = problem;
            Letter = letter;
            Points = 100;
            WrongCount = 0;
            Solved = false;
        }

        // الدرجة الحالية: صفر لو مش متحلتة، ولو اتحلت الدرجة ناقص 10 لكل خطأ ومش أقل من صفر
        public int Score
        {
            get
            {
                if (Solved == false)
                {
                    return 0;
                }

                int s = Points - (WrongCount * 10);
                if (s < 0)
                {
                    s = 0;
                }
                return s;
            }
        }

        // حالة المسألة زي ما بتظهر في الليست
        public string State
        {
            get
            {
                if (Solved == true)
                {
                    return "solved";
                }
                if (WrongCount > 0)
                {
                    return "attempted";
                }
                return "not solved";
            }
        }
    }
}
