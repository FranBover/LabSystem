using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Pedido
    {
        private int Id;
        private Cliente Cliente;
        private int Estado;
        private string nomEstado;
        private PedidoTipo Tipo;
        private DateTime fechaPedido;
        private String desc;
        private Decimal Viatico;
        private Decimal total;


        public int getId() { return this.Id; }
        public Cliente getCliente() { return this.Cliente; }
        public int getEstado() { return this.Estado; }
        public string getNomEstado() { return this.nomEstado; }
        public PedidoTipo getTipo() { return this.Tipo; }
        public DateTime getFecha() { return this.fechaPedido; }
        public string getDesc() { return this.desc; }
        public Decimal getViatico() { return this.Viatico; }
        public Decimal getTotal() { return this.total; }

        //
        public void setId(int id) { this.Id = id; }
        public void setCliente(Cliente cliente) { this.Cliente = cliente; }
        public void setEstado(int est) { this.Estado = est; }
        public void setNomEstado(string est) { this.nomEstado = est; }
        public void setTipo(PedidoTipo pedT) { this.Tipo = pedT; }
        public void setFecha(DateTime fech) { this.fechaPedido = fech; }
        public void setDesc(String desc) { this.desc = desc; }
        public void setViatico(Decimal viati) { this.Viatico = viati; }
        public void setTotal(Decimal total) { this.total = total; }
    }
}
