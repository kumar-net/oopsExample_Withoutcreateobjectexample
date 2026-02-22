namespace oopsExample_Withoutcreateobjectexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                //classname refrencevarible/objetname;
                myclass obj1;//In this situation memory will not allocate to class.beacuse here we are not create any object to class.
                             //here just we are creating refrence varible for our class.
                             //Console.WriteLine("obj1 value is:" + obj1.a);

                //case2====
                //if you create object for class then only memory will allocate to class memebrs and object data stored into hear memory meory in Ram.
                myclass obj2 = new myclass();
                Console.WriteLine(obj2.a);//calling or accessing the variable
                obj2.dispalydata();//calling or accessing method
                                   //without createing object you can not access instance variables outside class.

                Console.ReadLine();
            }
        }
    }
}
