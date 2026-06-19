using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ol_progr", "codditt")]
[Table("TTORLIST")]
[Index("ol_tipork", "ol_conto", "ol_codart", "ol_datcons", Name = "TTORLIST_i254_0")]
public partial class TTORLIST
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Numero Progressivo
    /// </summary>
    [Key]
    public int ol_progr { get; set; }

    /// <summary>
    /// Tipo Ordine (X=imp. di trasf Y=imp.prod H=ord.prod O=ord.forn.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_tipork { get; set; } = null!;

    /// <summary>
    /// Data massima per emissione ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ol_datord { get; set; }

    /// <summary>
    /// Cod. Fornitore
    /// </summary>
    public int ol_conto { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ol_codart { get; set; } = null!;

    /// <summary>
    /// Data consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ol_datcons { get; set; }

    /// <summary>
    /// Magazzino
    /// </summary>
    public short ol_magaz { get; set; }

    /// <summary>
    /// Magazzino 2
    /// </summary>
    public short ol_magaz2 { get; set; }

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ol_unmis { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ol_descr { get; set; }

    /// <summary>
    /// Colli da ordinare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_colli { get; set; }

    /// <summary>
    /// Quantità da ordinare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_quant { get; set; }

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ol_prezzo { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_scont1 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_scont2 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_scont3 { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short ol_codiva { get; set; }

    /// <summary>
    /// Prezzo in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ol_prezvalc { get; set; }

    /// <summary>
    /// Commessa (prod.)
    /// </summary>
    public int ol_commen { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ol_note { get; set; }

    /// <summary>
    /// Contropartita
    /// </summary>
    public short ol_controp { get; set; }

    /// <summary>
    /// Stampa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_stasino { get; set; } = null!;

    /// <summary>
    /// Rif. prop. ordine lavoraz.
    /// </summary>
    public int ol_olprogr { get; set; }

    /// <summary>
    /// Mag. impegno mp collegate
    /// </summary>
    public short ol_magimp { get; set; }

    /// <summary>
    /// Prezzo listino
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ol_prelist { get; set; }

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ol_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa (CA)
    /// </summary>
    public int ol_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ol_subcommeca { get; set; } = null!;

    /// <summary>
    /// Valore
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ol_valore { get; set; }

    /// <summary>
    /// Conto di Contropartita
    /// </summary>
    public int ol_contocontr { get; set; }

    /// <summary>
    /// Cod. Centro di C.A.
    /// </summary>
    public int ol_codcena { get; set; }

    /// <summary>
    /// EDescrizione aggiuntiva
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ol_desint { get; set; }

    /// <summary>
    /// Cod. vuoto
    /// </summary>
    public short ol_codvuo { get; set; }

    /// <summary>
    /// Unità misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ol_ump { get; set; }

    /// <summary>
    /// Cod. Valuta
    /// </summary>
    public short ol_codvalu { get; set; }

    /// <summary>
    /// Stato riga ordlist (S=confermato per suc. elab., F=congelato, blank=generato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_stato { get; set; } = null!;

    /// <summary>
    /// Ricalcola impegni (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_ricimp { get; set; } = null!;

    public int ol_codclie { get; set; }

    public int ol_lotto { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_misura3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_perqta { get; set; }

    /// <summary>
    /// Valore in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ol_valorev { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_scont6 { get; set; }

    /// <summary>
    /// Da controllare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_flcom { get; set; } = null!;

    /// <summary>
    /// Flag prz netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_flprznet { get; set; } = null!;

    /// <summary>
    /// Flag riga a forfait
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_flforf { get; set; } = null!;

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ol_matric { get; set; } = null!;

    /// <summary>
    /// Vers. d.b.
    /// </summary>
    public short ol_verdb { get; set; }

    /// <summary>
    /// Un. Mis. prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ol_umprz { get; set; } = null!;

    /// <summary>
    /// Quant.per umprz
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_qtap { get; set; }

    /// <summary>
    /// Prezzo un. per umprz
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ol_przp { get; set; }

    /// <summary>
    /// Prezzo un. per umprz in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ol_przpval { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short ol_fase { get; set; }

    /// <summary>
    /// cod. lav.
    /// </summary>
    public short ol_codlavo { get; set; }

    /// <summary>
    /// Tipo rda (O=ord fornit, H=lavoraz)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_rdatipork { get; set; } = null!;

    /// <summary>
    /// Anno Rda
    /// </summary>
    public short ol_rdaanno { get; set; }

    /// <summary>
    /// Serie Rda
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ol_rdaserie { get; set; } = null!;

    /// <summary>
    /// Numero rda
    /// </summary>
    public int ol_rdanum { get; set; }

    /// <summary>
    /// Riga rda
    /// </summary>
    public int ol_rdariga { get; set; }

    /// <summary>
    /// Rich . Offerta  obbligatoria S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_offreq { get; set; } = null!;

    /// <summary>
    /// Tipo ordine generato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_ortipork { get; set; } = null!;

    /// <summary>
    /// Anno ordine generato
    /// </summary>
    public short ol_oranno { get; set; }

    /// <summary>
    /// Serie ordine generato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ol_orserie { get; set; } = null!;

    /// <summary>
    /// Numero ordine generato
    /// </summary>
    public int ol_ornum { get; set; }

    /// <summary>
    /// Riga ordine
    /// </summary>
    public int ol_orriga { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int ol_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ol_pmvaldis { get; set; }

    /// <summary>
    /// Rag sociale fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_descr1 { get; set; }

    /// <summary>
    /// Des. mag 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_desmaga1 { get; set; }

    /// <summary>
    /// Des. mag 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_desmaga2 { get; set; }

    /// <summary>
    /// Des. mag impegni
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_desmagimp { get; set; }

    /// <summary>
    /// Des. iva
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ol_desciva { get; set; }

    /// <summary>
    /// Des. contropartita
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ol_descont { get; set; }

    /// <summary>
    /// Des.famiglia-linea
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_descfam { get; set; }

    /// <summary>
    /// des. centro ca
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ol_descena { get; set; }

    /// <summary>
    /// Des. commessa
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ol_descomm { get; set; }

    /// <summary>
    /// Des. valuta
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? ol_desvalu { get; set; }

    /// <summary>
    /// Des. lavorazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ol_deslavo { get; set; }

    /// <summary>
    /// Gest. del temporaneo(Esistente, nuovo, sganciato,cancellato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_gesttmp { get; set; } = null!;

    /// <summary>
    /// cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_cambio { get; set; }

    /// <summary>
    /// cod. p.finito padre (per espl. db)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_codpf { get; set; }

    /// <summary>
    /// Data validità DB (per espl. db)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ol_dtvaldb { get; set; }

    /// <summary>
    /// Data ini. compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ol_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ol_datfin { get; set; }

    /// <summary>
    /// Descr.  taglia del padre, come filtro (per i tipi Y)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ol_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia padre, come filtro (per i tipi Y)
    /// </summary>
    public short ol_tcindtagl { get; set; }

    /// <summary>
    /// Commessa 2 (CA)
    /// </summary>
    public int ol_commeca2 { get; set; }

    /// <summary>
    /// Sottocommessa 2
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ol_subcommeca2 { get; set; } = null!;

    /// <summary>
    /// Codice della Distinta Base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_disbas { get; set; }

    /// <summary>
    /// Riga della distinta base padre (solo Y,U)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ol_disbasriga { get; set; }

    /// <summary>
    /// Versione della distinta base
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ol_disbasvers { get; set; } = null!;

    /// <summary>
    /// Codice ciclo  (tipo rk &apos;H&apos;, &apos;T&apos; =  riferimenti al ciclo oppure &apos;Y&apos;, &apos;U&apos; = riga generato mov esploso)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_ciclo { get; set; }

    /// <summary>
    /// Versione del ciclo
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ol_ciclovers { get; set; } = null!;

    /// <summary>
    /// Revisione disegno
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? ol_revdis { get; set; }

    /// <summary>
    /// Codice della distinta base padre (solo Y,U)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ol_disbasp { get; set; }

    /// <summary>
    /// Escludi dagli anticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_noant { get; set; } = null!;

    /// <summary>
    /// Escludi dai posticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_nopos { get; set; } = null!;

    /// <summary>
    /// Escludi dagli annullamenti 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ol_noann { get; set; } = null!;
}
