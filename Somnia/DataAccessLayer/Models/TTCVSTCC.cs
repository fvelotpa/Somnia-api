using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "tt_progr")]
[Table("TTCVSTCC")]
public partial class TTCVSTCC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// progressivo record (univoco)
    /// </summary>
    [Key]
    public int tt_progr { get; set; }

    /// <summary>
    /// Codice commessa (PK virt)
    /// </summary>
    public int tt_commeca { get; set; }

    /// <summary>
    /// Codice famiglia(PK virt)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tt_codcfam { get; set; } = null!;

    /// <summary>
    /// Codice articolo(PK virt)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    /// <summary>
    /// Codice lavorazione(PK virt) (solo priana e attlavc e preventivo)
    /// </summary>
    public short tt_rcodlavo { get; set; }

    /// <summary>
    /// Tipo di origine dati &apos;M&apos;=movmag, &apos;L&apos;=lavcent &apos;P&apos; = priana &apos;A&apos;=attconsc &apos; &apos;=prev.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_rtipork { get; set; } = null!;

    /// <summary>
    /// n. preventivo
    /// </summary>
    public int tt_idprev { get; set; }

    /// <summary>
    /// riga preventivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_rigaprev { get; set; }

    /// <summary>
    /// tipo rk (lavcent e movmag)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_lcetipork { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    public short tt_lceanno { get; set; }

    /// <summary>
    /// serie docum.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_lceserie { get; set; } = null!;

    /// <summary>
    /// n. doc. di lav.
    /// </summary>
    public int tt_lcenumdoc { get; set; }

    /// <summary>
    /// riga movmag
    /// </summary>
    public int tt_lceriga { get; set; }

    /// <summary>
    /// riga progressivo (solo lavcent)
    /// </summary>
    public int tt_lcerigaa { get; set; }

    /// <summary>
    /// id rk di priana
    /// </summary>
    public int tt_paprogr { get; set; }

    /// <summary>
    /// id rk attconsc
    /// </summary>
    public int tt_accodattc { get; set; }

    /// <summary>
    /// Codice articolo figlio
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tt_rcodfigli { get; set; } = null!;

    /// <summary>
    /// Codice lavorazione (solo per righe lavcent)
    /// </summary>
    public short tt_rcodlavol { get; set; }

    /// <summary>
    /// Unità di misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_ump { get; set; } = null!;

    /// <summary>
    /// Quantità consunt
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    /// <summary>
    /// Valore consunt
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_valore { get; set; }

    /// <summary>
    /// Quantità prevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quantpr { get; set; }

    /// <summary>
    /// Valore prevista
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_valorepr { get; set; }

    /// <summary>
    /// ordinamento per la stampa prev/consunt. (a parità di linea/lavorazione, stesso ordinamento)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string tt_cvmordin { get; set; } = null!;

    /// <summary>
    /// tipo riga : A=articolo, F=famiglia, L=lavorazione D=descrittivo/titolo paragr. T=totale gruppo (ordinamento)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_cvmtiporiga { get; set; } = null!;

    /// <summary>
    /// Descrizione riga preventivo
    /// </summary>
    [Unicode(false)]
    public string? tt_cvmdescr { get; set; }

    /// <summary>
    /// note (interne)
    /// </summary>
    [Unicode(false)]
    public string? tt_cvmnote { get; set; }
}
