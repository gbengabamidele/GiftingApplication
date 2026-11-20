namespace Repository
{
    public class Class1 : Interface1 
    {
        public Class1()
        {
            // Constructor implementation
        }
        public int AddNumbers(int a, int b)
        {

            // Implementation of AddNumbers
            return a + b;
        }
        public int AddNumbers(int a, int b, int c)
        {
            // Implementation of AddNUmbers
            return a + b + c;
        }

        public float AddNumbers(float a, float b)
        {
            // Implementation of AddNumbers
            return a+ b;
        }
    }

    public class class2                        
    {
        Interface1 myInterface; 
        public class2(Interface1 _myInterface)
        {
            myInterface = _myInterface; 
        }

        public void calculator()

        {
            int Sum = myInterface.AddNumbers(10, 11);
            Console.WriteLine("The sum is: " + Sum);
        }
    }
}
