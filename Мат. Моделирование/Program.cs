using ClassLibrary2;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Security.Cryptography;

class Program
{

    public static async Task Main()
    {
        int Threads = 1000;
        ThreadPool.SetMinThreads(Threads, Threads);
        // Console.Clear();
        Stopwatch sw = Stopwatch.StartNew();
        string text = "+9y0pf30EUsNhI/OwVIHdUK98kQo0v1FFcNNiOs96kBytDiG93d/ZH8+cvO8TGSJhv0HSiLqyqPfCGCL3uKsm72k7wuXLwcaD9YTaCiQFct8F2IxPhp6B1G1caZBWRmj5hIZ4GJ3G1Lb0WXiJPhxptMX0NgIWf8A5hl/9kMUy/qdOx7qeH8JpJ5kSqGZaztQu1AwHTi3RtiWgIjjGRHcMwrc2bLNA8nr9ZEqU8H7pTtxoHrnK0JG1LkYcdNhJqldYsitF5RcXd214FwGU/HXvKKFRJXDO9qP3jRT9J+/7jyANs3kw+SYyn3g1oQAsdDZmVrqZqZRcnPMfBNJEphxOQI5EAHTs8QRsQcffFo48uPFVzlpNF2z6REFfMRIopszh+8VxkjTuiT/Iqd1r+xnTz7W1JNSgziirbVqbcuGKRnzzdkc9oroy3Gbj3Wia8OA06k0iWYSHQYNxyRx0NhQwCirV+dypGs8+M8rAlK4EQ6nJSvwrp4nt5KRKebsQrcKcC/nRLNbXIXMOZk8DEKKNw==";

        string[] allToken = new string[(int)Math.Pow(26,4)];
        int counter = 0;

        for (char i = 'A'; i <= 'Z'; i++)
        {
            for (char j = 'A'; j <= 'Z'; j++)
            {
                for (char n = 'A'; n <= 'Z'; n++)
                {
                    for (char k = 'A'; k <= 'Z'; k++)
                    {
                        allToken[counter++] = ($"{i}{j}{n}{k}");
                    }
                }
            }
        }
        Parallel.For(0,allToken.Length-1,new ParallelOptions {MaxDegreeOfParallelism = Threads}, (i, state) =>
        {
            string key = allToken[i];
            Cryptor cryptor = new Cryptor();
            Console.WriteLine($"{i}) {key}");

            if (cryptor.CorrectCode(text, key))
            {
                string decodingString = cryptor.Decoding(text, key);

                if (decodingString.Contains("РАСШИФРОВАННО"))
                {
                    System.Console.WriteLine($"Попытка №{i}\nКлюч - {key} \n Сообщение - {decodingString}");
                    state.Stop();
                    sw.Stop();
                    Console.WriteLine($"Прошло - {sw}");
                }
            }
        });

    }
}

