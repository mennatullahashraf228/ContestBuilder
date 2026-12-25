Contest Builder - C# Windows Forms (OOP project)
=================================================

HOW TO OPEN
1. افتح ContestBuilder.sln في Visual Studio.
2. اضغط F5.

لو Visual Studio قال إن الـ targeting pack ناقص:
Tools > Get Tools and Features > ".NET desktop development"

الشاشات
Form1  اختيار المسائل : ComboBox للـ topic، TextBox للبحث، ListBox بكل المسائل،
                        زرار Add و Remove و Clear، وعدّاد الاختيار، وزرار Next.
Form2  إعدادات الكونتست: الاسم والمدة، مع validation.
Form3  الكونتست        : الحروف A B C، الـ timer، و أزرار Solved و Wrong answer،
                        والمجموع، وزرار Open problem و Finish.
Form4  نافذة المسألة   : نص المسألة والرابط وزرار Copy link.

البيانات (من غير database)
problems.csv جنب البرنامج -> File.ReadAllLines + Split(',') -> List<Problem>
الأعمدة: Id,Name,Topic,Difficulty,Url

نصوص المسائل
statements\<Id>.txt  (ملف لكل مسألة، بيتنسخ مع الـ build)

الـ scoring
كل مسألة 100 درجة، وكل wrong answer بتنقص 10، والدرجة مش بتنزل تحت صفر.
المسألة اللي اتحلت بتتقفل، فالزرارين مش بيأثروا عليها تاني.

الـ 15 feature والتقسيم
Member 1 : Problem class - قراءة problems.csv - قايمة الـ topics
Member 2 : تعبئة ListBox بالمسائل - فلتر الـ ComboBox - البحث
Member 3 : Add و Remove و Clear - العدّاد و validation - Next
Member 4 : Form2 والـ validation - نافذة المسألة Form4
Member 5 : الحروف والليستة - الـ timer و Finish - الـ scoring
