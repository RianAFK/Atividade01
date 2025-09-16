// 1.
string nome;
int idade;
string cidade;
string area;
string hobbies;

Console.WriteLine("Digite seu nome:");
nome = Console.ReadLine();

Console.WriteLine("Digite sua idade:");
idade = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite à cidade em que mora:");
cidade = Console.ReadLine();

Console.WriteLine("Digite sua area da programação que mais gosta:");
area = Console.ReadLine();

Console.WriteLine("Digite seus hobbies:");
hobbies = Console.ReadLine();

Console.WriteLine($"Olá, seu nome é {nome}, você tem {idade} anos, você mora em {cidade}, sua area da programação que você mais gosta é {area}, e tem os hobbies: {hobbies}.");

// 2.
char letra;

Console.WriteLine("Digite uma letra:");
letra = Convert.ToChar(Console.ReadLine().ToUpper());

Console.WriteLine($"Você digitou a letra: {letra}");

//3.
int number1;
int number2;

Console.WriteLine("Digite o primeiro número:");
number1 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
number2 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine($"O primerio número é {number1}, o segundo número é {number2}, e a soma desses números é {number1 + number2}.");