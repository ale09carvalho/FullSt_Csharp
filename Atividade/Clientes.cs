namespace Atividade
{
    class Clientes
    {
        // Propriedades - Atributos
        public string nome { get; set; }
        public string endereco { get; set; }
        public float valor { get; protected set; }
        public float valor_imposto { get; protected set; }
        public float total { get; protected set; }

        // Método virtual para permitir reescrita nas subclasses
        public virtual void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_imposto = this.valor * 10 / 100; // imposto padrão 10%
            this.total = this.valor + this.valor_imposto;
        }
    }
}

