using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_POO {
    public class Produto {

        #region atributos
        // TODO: declarar atributos
        private string _descricao;
        private double _precoCusto;
        private double _margemLucro;

        #endregion

        #region construtores
        public Produto(string desc, double precoCusto, double margemLucro) {
            //TODO: lógica do construtor
            _descricao = desc;
            _precoCusto = precoCusto;
            _margemLucro = margemLucro / 100;
        }
        #endregion

        #region métodos de negócio
        public double ValorVenda() {
            //TODO: calcular valor de venda de acordo com a regra do produto
            return _precoCusto + (_precoCusto * _margemLucro); ;
        }

        public string NotaDeVenda() {
            //TODO: criar nota de venda formatada de acordo com a regra do produto

            return $"====== Nota de Venda ======\n\nProduto: {_descricao} \nValor de Venda: {ValorVenda():C2}";
        }
        #endregion
    }
}
