using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "mm_tipork", "mm_anno", "mm_serie", "mm_numdoc", "mm_riga")]
[Table("TTMOVPAR")]
public partial class TTMOVPAR
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mm_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mm_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int mm_riga { get; set; }

    /// <summary>
    /// Codice voce parcellazione
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mm_codvpar { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura/Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento (se usato da picking. è la rag-. soc del cliente)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    /// <summary>
    /// Prezzo (di fatturazione) in lire iva esclusa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prezzo { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont3 { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short mm_codiva { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq.
    /// </summary>
    public short mm_controp { get; set; }

    /// <summary>
    /// Riga movatt
    /// </summary>
    public int mm_mariga { get; set; }

    /// <summary>
    /// Tipo Stampa/omaggi/sc.merce
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_stasino { get; set; } = null!;

    /// <summary>
    /// Codice Linea (C.A.)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mm_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa di C.A.
    /// </summary>
    public int mm_commeca { get; set; }

    /// <summary>
    /// Subcommessa di C.A.
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca { get; set; } = null!;

    /// <summary>
    /// Valore magazzino (prezzo * qta - sconti, tranne che per c/lav dove prezzo=prz lavoraz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }

    /// <summary>
    /// Codice Conto di Contropartita (C.A.)
    /// </summary>
    public int mm_contocontr { get; set; }

    /// <summary>
    /// Codice Centro (C.A.)
    /// </summary>
    public int mm_codcena { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mm_note { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_ultagg { get; set; }

    /// <summary>
    /// Data ini. compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_datfin { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int mm_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S Q=solo qtafiglio  V=solo valore padre
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_pmvaldis { get; set; }

    /// <summary>
    /// Tipo riga parc. : C=compenso N=non soggetti K=cassa comm.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tiporiga { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_desciva { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descove { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mm_descfam { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descomm { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descena { get; set; }

    /// <summary>
    /// Codice Controp. costo/spesa
    /// </summary>
    public short mm_contropac { get; set; }

    /// <summary>
    /// Codice Conto di Contropartita (C.A.) costo/spesa
    /// </summary>
    public int mm_contoconac { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descoveac { get; set; }

    /// <summary>
    /// Tipo Documento fatt. acconto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mm_actipo { get; set; }

    /// <summary>
    /// Anno fattura cconto
    /// </summary>
    public short mm_acanno { get; set; }

    /// <summary>
    /// Serie fattura acconto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mm_acserie { get; set; }

    /// <summary>
    /// Numero fattura acconto
    /// </summary>
    public int mm_acnum { get; set; }

    /// <summary>
    /// Tipo inputazione V=valore (forfait) Q=qta P=prezzo e qta X=qta e valore (da tabvpar)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipoinp { get; set; } = null!;
}
