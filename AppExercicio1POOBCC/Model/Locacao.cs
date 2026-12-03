using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicio1POOBCC.Model
{
    public class Locacao
    {
        //Carro (idLocacao, idCarro, idCliente, valorLocado, dataInicio, dataFim)

        public int idLocacao;

        public int idCarro;

        public int idCliente;

        public double valorLocado;

        public DateTime DataInicio;

        public DateTime DataFim;
    }
}
