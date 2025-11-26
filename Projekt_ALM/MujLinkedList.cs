using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt_ALM
{
    class MujLinkedList
    {
        public Node head;
        public Node tail;
        public int pocet;

        public MujLinkedList()
        {
            head = null;
            tail = null;
            pocet = 0;
        }

        
        public Node PridejNaKonec(Zaznam zaznam)
        {
            Node novy = new Node(zaznam);

            if (head == null)
            {
                head = tail = novy;
            }
            else
            {
                tail.dalsi = novy;
                novy.predchozi = tail;
                tail = novy;
            }

            pocet++;
            return novy;
        }

        
        public Node PridejZaNode(Node aktualni, Zaznam zaznam)
        {
            if (aktualni == null)
                return PridejNaKonec(zaznam);

            Node novy = new Node(zaznam);
            novy.dalsi = aktualni.dalsi;
            novy.predchozi = aktualni;

            if (aktualni.dalsi != null)
                aktualni.dalsi.predchozi = novy;
            aktualni.dalsi = novy;

            if (aktualni == tail)
                tail = novy;

            pocet++;
            return novy;
        }

       
        public void SmazNode(Node node)
        {
            if (node == null)
                return;

            if (node.predchozi != null)
                node.predchozi.dalsi = node.dalsi;
            else
                head = node.dalsi;

            if (node.dalsi != null)
                node.dalsi.predchozi = node.predchozi;
            else
                tail = node.predchozi;

            pocet--;
        }
    }

}
