using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "ri_codrica")]
[Table("TTNNRICAMBI")]
public partial class TTNNRICAMBI
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) record ricambi
    /// </summary>
    [Key]
    public int ri_codrica { get; set; }

    /// <summary>
    /// cod. lead
    /// </summary>
    public int ri_codlead { get; set; }

    /// <summary>
    /// Codice id chiamata (anche zero?)
    /// </summary>
    public int ri_codchia { get; set; }

    /// <summary>
    /// n. commessa
    /// </summary>
    public int ri_commeca { get; set; }

    /// <summary>
    /// cod. articolo del ricambio (reale, da scaricare)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ri_codart { get; set; } = null!;

    /// <summary>
    /// descr. articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ri_descr { get; set; } = null!;

    /// <summary>
    /// descr. articolo (2. a parte)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string ri_desint { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ri_note { get; set; }

    /// <summary>
    /// num matricola (solo se qta = 1)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ri_matric { get; set; }

    /// <summary>
    /// generato impegno N = no S=Si
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ri_genimp { get; set; } = null!;

    /// <summary>
    /// cod. centro di costo CA
    /// </summary>
    public short ri_codcena { get; set; }

    /// <summary>
    /// cod. conto di CA (-&gt;anagca)
    /// </summary>
    public int ri_contoca { get; set; }

    /// <summary>
    /// cod. linea/fam (CA)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ri_codcfam { get; set; } = null!;

    /// <summary>
    /// un. misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ri_unmis { get; set; } = null!;

    /// <summary>
    /// quant prevista costo (anche zero)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_quant { get; set; }

    /// <summary>
    /// Costo unitario (anche zero)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal? ri_prezzo { get; set; }

    /// <summary>
    /// Valore costo  previsto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? ri_valore { get; set; }

    /// <summary>
    /// Tipo addebito riga blank=no offerta P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ri_tipoadde { get; set; } = null!;

    /// <summary>
    /// un. misura fatturazione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ri_unmisfa { get; set; } = null!;

    /// <summary>
    /// quant prevista da fatturare  (anche zero)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_quantfa { get; set; }

    /// <summary>
    /// prezzo unitario da fatturare (anche zero)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal? ri_prezzofa { get; set; }

    /// <summary>
    /// Valore   previsto da fatturare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? ri_valorefa { get; set; }

    /// <summary>
    /// offerta emessa/confermata  N=non emessa E=emessa S=confermata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ri_conferm { get; set; } = null!;

    /// <summary>
    /// cod. magazzino da cui prelevo
    /// </summary>
    public short ri_codmaga { get; set; }

    /// <summary>
    /// Cod. Causale Magaz. scarico
    /// </summary>
    public short ri_causale { get; set; }

    /// <summary>
    /// cod. iva
    /// </summary>
    public short ri_codiva { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq. (CG) per ev. emissione fattura
    /// </summary>
    public short ri_controp { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ri_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ri_opnome { get; set; }

    /// <summary>
    /// campo libero stringa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ri_libstr1 { get; set; }

    /// <summary>
    /// campo libero intero
    /// </summary>
    public short ri_libint1 { get; set; }

    /// <summary>
    /// fatturato materiale con BSVEBOLL (forse domani anche con BSCSFICH) ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ri_fatturato { get; set; } = null!;

    /// <summary>
    /// scaricato materiale ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ri_scamat { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ri_motipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short ri_moanno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ri_moserie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int ri_monumord { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    public int ri_moriga { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ri_mmtipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short ri_mmanno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ri_mmserie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int ri_mmnumdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int ri_mmriga { get; set; }

    /// <summary>
    /// cod (id) attività prevista di commessa (obbligatorio)
    /// </summary>
    public int ri_codattp { get; set; }

    /// <summary>
    /// cod (id) attività consuntiva di commessa (obbligatorio) se è stato scaricata (si scarica con un attività consuntiva)
    /// </summary>
    public int ri_codattc { get; set; }

    /// <summary>
    /// 1.o sconto &apos; da qui rel 14 /bus 2009
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scont2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scont3 { get; set; }

    /// <summary>
    /// 4.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scont4 { get; set; }

    /// <summary>
    /// 5.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scont5 { get; set; }

    /// <summary>
    /// 6.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scont6 { get; set; }

    /// <summary>
    /// 1.o sconto fatt.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scontfa1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scontfa2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scontfa3 { get; set; }

    /// <summary>
    /// 4.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scontfa4 { get; set; }

    /// <summary>
    /// 5.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scontfa5 { get; set; }

    /// <summary>
    /// 6.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_scontfa6 { get; set; }

    /// <summary>
    /// Cod. Contropartita costo-scarico (costo e contropartita di cadc)
    /// </summary>
    public short ri_contropco { get; set; }

    /// <summary>
    /// Tipo Documento per fatturaz a cliente (quando i materiali sono stati prima scaricati internamente con tipork &apos;Z&apos;)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ri_mmtiporkf { get; set; } = null!;

    /// <summary>
    /// Anno per fatturaz a cliente
    /// </summary>
    public short ri_mmannof { get; set; }

    /// <summary>
    /// Serie documento per fatturaz a cliente
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ri_mmserief { get; set; } = null!;

    /// <summary>
    /// Numero documento per fatturaz a cliente
    /// </summary>
    public int ri_mmnumdocf { get; set; }

    /// <summary>
    /// Riga documento per fatturaz a cliente
    /// </summary>
    public int ri_mmrigaf { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int ri_codleaddest { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ri_subcommeca { get; set; } = null!;
}
