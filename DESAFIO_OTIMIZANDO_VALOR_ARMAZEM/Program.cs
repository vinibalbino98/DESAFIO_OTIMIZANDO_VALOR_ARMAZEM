using System;
using System.Linq;

namespace OtimizandoValorArmazem {
    class Program {
        static void Main(string[] args) {
            while(true) {
                Console.WriteLine("Informe a capacidade total do armazém (C) ou 0 para sair:");
                int C = int.Parse(Console.ReadLine());
                if(C == 0) {
                    break;
                }

                Console.WriteLine("Informe o número de produtos (N):");
                int N = int.Parse(Console.ReadLine());

                int[] prices = new int[N];
                int[] volumes = new int[N];

                Console.WriteLine("Informe os preços separados por espaço:");
                prices = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

                Console.WriteLine("Informe os volumes separados por espaço:");
                volumes = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

                int result = MaxWarehouseValue(C, N, prices, volumes);
                Console.WriteLine($"Valor máximo armazenado: {result}");
                Console.WriteLine();
            }
        }

        public static int MaxWarehouseValue(int C, int N, int[] prices, int[] volume) {
            int[,] dp = new int[N + 1, C + 1];

            for(int i = 1; i <= N; i++) {
                for(int w = 0; w <= C; w++) {
                    if(volume[i - 1] <= w) {
                        dp[i, w] = Math.Max(dp[i - 1, w],
                                            dp[i - 1, w - volume[i - 1]] + prices[i - 1]);
                    }
                    else {
                        dp[i, w] = dp[i - 1, w];
                    }
                }
            }

            return dp[N, C];
        }
    }
}
