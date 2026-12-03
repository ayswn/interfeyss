namespace interfeyss
{
    public interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }

    public interface IOutput2
    {
        void ShowEven();
        void ShowOdd();
    }

    public interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);
    }

    public class Array : ICalc, IOutput2, ICalc2
    {
        public int[] numbers;

        public Array(int[] numbers)
        {
            this.numbers = numbers;
        }

        public int Less(int valueToCompare)
        {
            int count = 0;

            foreach (var item in numbers)
            {
                if (item < valueToCompare)
                {
                    count++;
                }
            }

            return count;
        }

        public int Greater(int valueToCompare)
        {
            int count = 0;

            foreach (var item in numbers)
            {
                if (item > valueToCompare)
                {
                    count++;
                }
            }

            return count;
        }

        public void ShowEven()
        {
            foreach (var item in numbers)
            {
                if (item % 2 == 0)
                {
                    Console.Write(item + " ");
                }
            }

            Console.WriteLine();
        }

        public void ShowOdd()
        {
            foreach (var item in numbers)
            {
                if (item % 2 != 0)
                {
                    Console.Write(item + " ");
                }
            }

            Console.WriteLine();
        }

        public int CountDistinct()
        {
            int count = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                bool isUnique = true;

                for (int j = 0; j < i; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        isUnique = false;
                        break;
                    }
                }

                if (isUnique)
                {
                    count++;
                }
            }

            return count;
        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;

            foreach (var item in numbers)
            {
                if (item == valueToCompare)
                {
                    count++;
                }
            }

            return count;
        }
    }




    internal class Program
    {
        static void Main(string[] args)
        {

            int[] nums = { 5, 2, 8, 2, 10, 7, 5, 3 };

            Array arr = new Array(nums);

            Console.WriteLine("Less: " + arr.Less(6));

            Console.WriteLine("Greater: " + arr.Greater(6));

            Console.Write("Even: ");
            arr.ShowEven();

            Console.Write("Odd: ");
            arr.ShowOdd();

            Console.WriteLine("Distinct: " + arr.CountDistinct());

            Console.WriteLine("Equal: " + arr.EqualToValue(5));

        }
    }
}
