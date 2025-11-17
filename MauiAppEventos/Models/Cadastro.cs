namespace MauiAppEventos.Models
{
    public class Cadastro
    {
        public  Participantes custoparticipante { get; set; }

        public  int Qntparticipantes { get; set; }
        public DateTime datainicio { get; set; }

        public DateTime datatermino { get; set; }

        public double CustoTotal
        {
            get
            {

                double Participantes = Qntparticipantes * custoparticipante;

                double Total = Qntparticipantes * custoparticipante;

                return Total;
            }
        }

    }
}
