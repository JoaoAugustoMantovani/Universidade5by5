namespace Univerdade5by5.Models
{
    public class Student
    {
        public int RA { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public List<Phone> Phones { get; set; } = new List<Phone>();

        public Student(int ra, string name, string cpf, List<Phone> phone)
        {
            RA = ra;
            Name = name;
            CPF = cpf;
            Phones = phone;
        }

        public Student(int ra, string name, string cpf)
        {
            RA = ra;
            Name = name;
            CPF = cpf;
        }


        public override string ToString()
        {
            string telefones = "nulo";

            if (Phones.Count > 0)
            {
                var textos = new List<string>();

                foreach (var phone in Phones)
                {
                    string texto = phone.Number;

                    if (!string.IsNullOrEmpty(phone.Type))
                    {
                        texto += $" ({phone.Type})";
                    }

                    textos.Add(texto);
                }

                telefones = string.Join(", ", textos);
            }

            return $"RA: {RA}\nNome: {Name}\nCPF: {CPF}\nTelefone: {telefones}\n\n";
        }
    }
}
