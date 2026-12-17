using System.Security.Cryptography.X509Certificates;

namespace Lab3
{
    public class White
    {
        public double Task1(int n)
        {
            double averageHeight = 0;

            // code here
            for (int i = 0; i < n; i++)
            {
                averageHeight += double.Parse(Console.ReadLine()!);
            }
            if (n > 0)
                averageHeight /= n;

            // end

            return averageHeight;
        }
        public double Task2(int n)
        {
            double bestResult = 0;

            // code here
            for (int i = 0; i < n; i++)
            {
                double time = double.Parse(Console.ReadLine()!);
                if (i == 0 || time < bestResult)
                    bestResult = time;
            }

            // end

            return bestResult;
        }
        public int Task3(int n, double limit)
        {
            int count = 0;

            // code here
            for (int i = 0; i < n; i++)
            {
                double time = double.Parse(Console.ReadLine()!);
                if (time <= limit)
                    count++;
            }

            // end

            return count;
        }
        public int Task4(int maxAmount)
        {
            int hours = 0;

            // code here
            int amount = int.Parse(Console.ReadLine()!);
            while (amount < maxAmount)
            {
                if (hours % 5 != 4)
                    amount++;
                else
                    amount -= 2;

                hours++;
            }

            // end

            return hours;
        }
        public double Task5(int r, int type)
        {
            double area = 0;

            // code here
            double square = (double)r * r;
            switch (type)
            {
                case 1:
                    area = square;
                    break;
                case 2:
                    area = Math.PI * square;
                    break;
                case 3:
                    area = Math.Sqrt(3) * square / 4;
                    break;
            }

            // end

            return area;
        }
    }
}
