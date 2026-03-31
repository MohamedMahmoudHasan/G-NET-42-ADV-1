namespace G_NET_42_ADV_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
//Q1: What is a generic class? Why use generics?

//generic class is a template that allows you to define a class with placeholders
// Type Safety , Code Reusability , Better Performance and Cleaner Code

//Q3:What are multiple type parameters?

//Multiple type parameters allow you to define a template that uses two or more independent placeholders.

//Q4: What is a generic method? Write Swap<T> method.

//generic method can perform the same logic on different data types without needing multiple versions of the same code.

//Q6: What is a generic interface? Write IRepository<T>

//generic interface is a contract that defines a set of methods or properties without specifying the exact data types they use


//struct -> value type
//class -> ref type
//new() -> default ctor
//interface  -> implement this Interface
//base class  -> implement this class or any of his subs

//Q12: How do you apply multiple constraints? Write an example.

//Add -> ,  :)

//Q13: What does the 'default' keyword do in generics?

//the default keyword is used to get the "baseline" or "initial" value of a type parameter $T$ when you don't know what $T$ actually is

//Q15: What is covariance? Explain the 'out' keyword.

//Covariance allows you to use a more derived type (a "child") than originally specified. In C#, this is applied to generic interfaces using the out keyword.

//Q16: What is contravariance? Explain the 'in' keyword.

//Contravariance is the exact opposite. It allows you to use a more generic (a "parent") type than originally specified. This uses the in keyword.

//Q17: What is the difference between covariance and contravariance?

//Covariance (out)
//"Down" the hierarchy (Child → Parent)

//Contravariance (in)
//"Up" the hierarchy(Parent → Child)

//Q18: How do static members work in generic types ?

//If you have List<int> and List<string>, they each have their own separate for static variables.

//Q19: How can you inherit from a generic class?

//1. Specify the type (Concrete Inheritance)
//2. Pass the generic type along
//3. Add more parameters