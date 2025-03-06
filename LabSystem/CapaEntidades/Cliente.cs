using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Cliente
    {
        private int id { get; set; }
        private int idIva { get; set; }
        private string descIva { get; set; }
        private long cuit { get; set; }
        private string razonSocial { get; set; }
        private string  nombre { get; set; }
        private int privPub { get; set; }

        //setters
        public void setId(int id) { this.id = id; }
        public void setidIva(int idIva) { this.idIva = idIva; }
        public void setDescIva(string descIva) { this.descIva = descIva; }
        public void setcuit(long cuit) { this.cuit = cuit; }
        public void setrazonSocial(string razonSocial) { this.razonSocial = razonSocial; }
        public void setnombre(string nombre) { this.nombre = nombre; }
        public void setprivPubid(int privPub) { this.privPub = privPub; }

        //getters
        public int getId() { return this.id; }
        public int getIdIva() { return this.idIva; }
        public string getDescIva() { return this.descIva; }
        public long getcuit() { return this.cuit; }
        public string getrazonSociak() { return this.razonSocial; }
        public string getnombre() { return this.nombre; }
        public int getprivPuba() { return this.privPub; }
    }
}
