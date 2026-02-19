using System;

namespace seungwhan
{
    class mainapp
    {
        static int T;
        static long N;
        static List<long> dN = new List<long>(); //d(disrupted)N = 분해당한 N
        static long X = 0;
        static int surren = -1; //항복!!!!!
        static bool success;
        static int trigger = 0;
        static void Main(string[] args)
        {
            trigger = 0;
            printer();
        }

        static bool trapcard()//activated...
        {
            if (N == 1)
            {
                X = 1;
                trigger = 1;
                return true;
            }
            disrupter();
            foreach (int x in dN)
            {
                if (x >= 10)
                {
                    return false;
                }
            }
            dN.Sort(); //뭐야 정렬 기능이 이미 있었네~
            foreach (long d in dN) //X는 0부터 시작함
            {
                X = X * 10 + d; //dN 안에있는 값을 d로 하나씩 가져오면서 10의 n승씩 곱해서 붙여주는 거 ㅋ
            }
            return true;
        }

        static void disrupter()
        {
            dN.Clear(); //혹시 몰라서 붙임
            if (trigger == 1)
            {
                X = 1;
                return;
            }
            else
            {
                divider(); //9864시도
                factorizer(); //9864가 성공하고 남든 실패해서 왔든 일단 거쳐라
            }
        }
        
        static void divider()//구팔육사 구조
        {
            while(N%9 == 0)
            {
                dN.Add(9);
                N /= 9;
            }
            while(N%8 == 0)
            {
                dN.Add(8);
                N /= 8;
            }
            while(N%6 == 0)
            {
                dN.Add(6);
                N /= 6;
            }
            while(N%4 == 0)
            {
                dN.Add(4);
                N /= 4;
            }
        }

        static void factorizer()
        {
            for (long i = 2; i * i <= N; i++)
            {
                while (N % i == 0)
                {
                    dN.Add(i);
                    N /= i;
                }
            }
            if (N > 1)
            {
                dN.Add(N);
            }
        }
        
        static void printer()
        {
            T = int.Parse(Console.ReadLine());
            for (int f = 0; f < T; f++) //값을 T개 출력해야한대
            {
                N = int.Parse(Console.ReadLine());
                X = 0;
                success = trapcard();
                if (!success) //힘들었다...
                {
                    Console.WriteLine($"{surren}");
                }
                else
                {
                    Console.WriteLine($"{X}");
                }
                trigger = 0;
            }
        }
    }
}