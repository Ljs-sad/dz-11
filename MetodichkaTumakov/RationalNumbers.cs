namespace MetodichkaTumakov
{
    [DeveloperInfo("Alice", DevelopmentDate = "2008-07-11")]
    [DeveloperInfo("Vasya")]
    public class RationalNumbers
    {
        private int _numerator;
        private int _denominator;

        private static long GreatestCommonDivisor(long a, long b)
        {
            while (b != 0)
            {
                long temp = b;
                b = a % b;
                a = temp;
            }
            return a == 0 ? 1 : a;
        }

        public RationalNumbers(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));

            long num = numerator;
            long den = denominator;

            if (den < 0)
            {
                num = -num;
                den = -den;
            }

            long gcd = GreatestCommonDivisor(Math.Abs(num), den);
            num /= gcd;
            den /= gcd;

            checked
            {
                _numerator = (int)num;
                _denominator = (int)den;
            }
        }

        public static bool operator ==(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Equals(rational2);
        }

        public static bool operator !=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return !rational1.Equals(rational2);
        }

        public static RationalNumbers operator +(RationalNumbers rational1, RationalNumbers rational2)
        {
            int numerator = rational1._numerator * rational2._denominator + rational2._numerator * rational1._denominator;
            int denominator = rational1._denominator * rational2._denominator;
            return new RationalNumbers(numerator, denominator);
        }

        public static RationalNumbers operator -(RationalNumbers rational1, RationalNumbers rational2)
        {
            int numerator = rational1._numerator * rational2._denominator - rational2._numerator * rational1._denominator;
            int denominator = rational1._denominator * rational2._denominator;
            return new RationalNumbers(numerator, denominator);
        }

        public static bool operator >(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1._numerator * rational2._denominator > rational2._numerator * rational1._denominator;
        }

        public static bool operator <(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1._numerator * rational2._denominator < rational2._numerator * rational1._denominator;
        }

        public static bool operator >=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1._numerator * rational2._denominator >= rational2._numerator * rational1._denominator;
        }

        public static bool operator <=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1._numerator * rational2._denominator <= rational2._numerator * rational1._denominator;
        }

        public static RationalNumbers operator ++(RationalNumbers num1)
        {
            return new RationalNumbers(num1._numerator + num1._denominator, num1._denominator);
        }


        public static implicit operator float(RationalNumbers rational)
        {
            return (float)rational._numerator / rational._denominator;
        }

        public static implicit operator int(RationalNumbers rational)
        {
            return (int)rational._numerator / rational._denominator;
        }

        public static RationalNumbers operator *(RationalNumbers rational1, RationalNumbers rational2)
        {
            int numerator = rational1._numerator * rational2._numerator;
            int denominator = rational1._denominator * rational2._denominator;
            return new RationalNumbers(numerator, denominator);
        }

        public static RationalNumbers operator /(RationalNumbers rational1, RationalNumbers rational2)
        {
            if (rational2._numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно.");
            }
            int numerator = rational1._numerator * rational2._denominator;
            int denominator = rational1._denominator * rational2._numerator;
            return new RationalNumbers(numerator, denominator);
        }

        public static RationalNumbers operator %(RationalNumbers num1, RationalNumbers num2)
        {
            return new RationalNumbers(num1._numerator / num1._denominator % num2._numerator * num2._denominator, num1._denominator);
        }

        public override bool Equals(object? obj)
        {
            if (obj is RationalNumbers other)
            {
                return this._numerator * other._denominator == other._numerator * this._denominator;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_numerator, _denominator);
        }

        public override string ToString()
        {
            return $"{_numerator}/{_denominator}";
        }
    }
}
