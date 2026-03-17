using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal1 a = new Animal1("12");
            Animal b = new Animal1("34");
            a.method1();
            a.method2();
            a.method3();
            Console.WriteLine();
            b.method1();
            b.method2();
            b.method3();
            Console.WriteLine();
            Animal2 c = new Animal2("56");
            Animal d = new Animal2("78");
            c.method1();
            c.method2();
            c.method3();
            Console.WriteLine();
            d.method1();
            d.method2();
            d.method3();
            Console.WriteLine();
            Number num1 = new Number(3, 5);
            Number num2 = new Number(2, 10);
            num1.tru(num2);
            num1.Print();
        }
    }
    public abstract class Animal
    {
        private string _name;
        public string Name => _name;
        public Animal(string name)
        {
            _name = name;
        }
        public void method1()
        {
            Console.WriteLine("method 1");
        }
        public virtual void method2()
        {
            Console.WriteLine("method 2");
        }
        public abstract void method3();
    }
    public class Animal1 : Animal
    {
        public Animal1(string name) : base(name) { }
        public new void method1()
        {
            Console.WriteLine("method 1-1");
        }
        public override void method2()
        {
            Console.WriteLine("method 2-1");
        }
        public override void method3()
        {
            Console.WriteLine("method 3-1");
        }
    }
    public class Animal2 : Animal
    {
        public Animal2(string name) : base(name) { }
        public override void method3()
        {
            Console.WriteLine("method 3-2");
        }
    }
    public class Number
    {
        private double _re;
        private double _im;
        public double Re => _re;
        public double Im => _im;
        public Number(double re, double im)
        {
            _re = re;
            _im = im;
        }
        public void cong(Number number)
        {
            _re += number._re;
            _im += number._im;
        } 
        public void tru(Number number)
        {
            _re -= number._re;
            _im -= number._im;
        }
        public string dau()
        {
            if (_im >= 0)
            {
                return "+";
            }
            return "-";
        }
        public void Print()
        {
            if (_re!=0 && _im != 0)
            {
                Console.WriteLine($"{_re}{dau()}{Math.Abs(_im)}i");
            }
            else if(_im==0) 
            {
                Console.WriteLine($"{_re}");
            }
            else
            {
                Console.WriteLine($"{_im}i");
            }
        }
    }
}
