using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe parcelle/notule
/// </summary>
[PrimaryKey("mm_numdoc", "mm_anno", "mm_serie", "mm_tipork", "mm_riga", "codditt")]
[Table("movpar")]
public partial class movpar
{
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
    /// Unita&apos; di misura (i tre valori)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    /// <summary>
    /// Descrizione riga documento
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    /// <summary>
    /// Quantita&apos;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    /// <summary>
    /// Prezzo unit.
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
    /// 0 = LIBERO 1= collegate Righe movatt
    /// </summary>
    public int mm_mariga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_stasino { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string mm_codcfam { get; set; } = null!;

    public int mm_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca { get; set; } = null!;

    /// <summary>
    /// Valore  (prezzo * qta - sconti, di solito)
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
    /// note (testo)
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
    /// Tipo riga parc. : C=compenso N=spese antic. dallo studio K=cassa comm. S=spese generali T=spese ant. dal cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tiporiga { get; set; } = null!;

    /// <summary>
    /// Codice Controp. costo/spesa
    /// </summary>
    public short mm_contropac { get; set; }

    /// <summary>
    /// Codice Conto di Contropartita (C.A.) costo/spesa
    /// </summary>
    public int mm_contoconac { get; set; }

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
