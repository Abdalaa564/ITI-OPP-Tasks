using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    public class ComplexNumber
    {
        public double real {  get; set; }
        public double imaginary { get; set; }
        public ComplexNumber() : this(0, 0) { }
        public ComplexNumber(double _real) : this(_real, 0) { }
        public ComplexNumber(double _real, double _imaginary) { 
            real = _real; imaginary = _imaginary;
        }
        public double GetMagnitude() {
            return Math.Pow((real * real + imaginary * imaginary), 0.5); //(real * real + imaginary * imaginary) ** 0.5;
        }

        //Complex operator +(/* this */ , const Complex right)
        //{
        //    Complex result;
        //    result.real= real+ right.real;
        //    result.img= this->imaginary + right.imaginary;
        //    return result;
        //}  ايه الفرق
        public static ComplexNumber operator + (ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.real + b.real, a.imaginary + b.imaginary);
        }
        public static ComplexNumber operator - (ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.real - b.real, a.imaginary - b.imaginary);
        }
        public static ComplexNumber operator ++ (ComplexNumber d) 
        { 
            return new ComplexNumber(++d.real, ++d.imaginary);
        } 
        public static ComplexNumber operator -- (ComplexNumber d) 
        { 
            return new ComplexNumber(--d.real, --d.imaginary);
        }

        public static bool operator <=(ComplexNumber a, ComplexNumber b)
        {
            return a.real * a.real + a.imaginary * a.imaginary <= b.real * b.real + b.imaginary * b.imaginary;
        }
        public static bool operator >=(ComplexNumber a, ComplexNumber b)
        {
            return a.real * a.real + a.imaginary * a.imaginary >= b.real * b.real + b.imaginary * b.imaginary;
        }

        public static implicit operator double(ComplexNumber C)
        {
            return C.real + C.imaginary;
        }
        public static explicit operator ComplexNumber(double Input)
        {
            return new ComplexNumber(Input, Input); //(Input, 0)
        }
        public static explicit operator ComplexNumber(int Input)
        {
            return new ComplexNumber(Input, Input);  //(Input, 0)
        }


        public override string ToString()
        {
            return $"real: {real}, imaginary:{imaginary}";
        }

        public override bool Equals(object? obj)
        {
            //ComplexNumber? x = (ComplexNumber)obj;
            ComplexNumber? x = obj as ComplexNumber;
            if (x == null) { return false; }
            if (object.ReferenceEquals(this, x)) { return true; }
            if (this.GetType() != x.GetType()) { return false; }
            return this.real == x.real && this.imaginary == x.imaginary;
        }
    }
}
