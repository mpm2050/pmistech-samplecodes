namespace Encapsulation
{
    internal class Program
    {
        class ClassForEncapsulation
        {

            int property1 { get; set; }
            string property2 { get; set; }
            void method1()
            {
                Console.WriteLine("Method1 is called");
            }
            void method2()
            {
                Console.WriteLine("Method2 is called");

            }

            public void CallForProcess(int property1, string property2)
            {
                SetProperty(property1, property2);
                method2();
                method1();
            }
            public void SetProperty(int _property1, string _property2)
            {
                property1 = property1;
                property2 = property2;
            }

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            ClassForEncapsulation objClassForEncapsulation = new ClassForEncapsulation();
                        //Example for Encapsulation
            //Hiding hides the inner data
            //Provide access to operation only
            //We dont have access to property1 property2 method1, method2 but 
            //we have only access to the essential operaton which is used by the user

            objClassForEncapsulation.CallForProcess(3,"2");
        }
    }

  
}
