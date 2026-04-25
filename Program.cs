const double constanteg = 9.80665;
double velocidade, graus, radiano, altura, alcance;
Console.WriteLine("-- Projétil --");

Console.Write("Entre com a velocidade, em m/s..:");
velocidade = Convert.ToDouble(Console.ReadLine());
Console.Write("Entre com o ângulo, em graus....:");
graus = Convert.ToDouble(Console.ReadLine());

radiano= graus * Math.PI / 180;

altura = Math.Pow(velocidade * Math.Sin(radiano), 2) / (2 * constanteg);
alcance = (Math.Pow(velocidade, 2) * Math.Sin(radiano * 2)) / constanteg;
Console.WriteLine($"Alcance........: {alcance:N2} m");
Console.WriteLine($"Altura máxima..: {altura:N2} m");

