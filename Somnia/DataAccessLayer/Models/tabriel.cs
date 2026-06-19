using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati per rielaborazione bollati
/// </summary>
[PrimaryKey("codditt", "tb_tipork", "tb_utipreg", "tb_unumreg", "tb_annoes", "tb_pcodiva")]
[Table("tabriel")]
public partial class tabriel
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo dati rielaboraz. : G=libro giornale(tabanaz)  D=dati ultimi reg. iva(tabduri) P=progressivi reg. iva(tabpriv) M=progr definitivi mgazzino C= progr definitivi c/to lavoro e c/to visione T= progr definitivi matricole
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipork { get; set; } = null!;

    /// <summary>
    /// Tipo Registro iva (solo per tipork = D o = P)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_utipreg { get; set; } = null!;

    /// <summary>
    /// Numero registro (solo se D o P )
    /// </summary>
    [Key]
    public short tb_unumreg { get; set; }

    /// <summary>
    /// anno iva (oppure cod. esercizio, se LG con div. esercizi, oppure 0 se LG continuo)
    /// </summary>
    [Key]
    public short tb_annoes { get; set; }

    /// <summary>
    /// cod. iva (solo per tipork=P)
    /// </summary>
    [Key]
    public short tb_pcodiva { get; set; }

    /// <summary>
    /// Data ultima registrazione PN (no per P)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_udatreg { get; set; }

    /// <summary>
    /// Numero ultima registrazione PN (no per P)
    /// </summary>
    public int tb_unureg { get; set; }

    /// <summary>
    /// numero ultima pagina del registro (no per P)
    /// </summary>
    public int tb_unumpag { get; set; }

    /// <summary>
    /// Imponibile (solo per P)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_imponib { get; set; }

    /// <summary>
    /// Imposta (solo per P)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_imposta { get; set; }

    /// <summary>
    /// Totale progress. dare (per G)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_prdalg { get; set; }

    /// <summary>
    /// Tot progr. avere (per G)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_pravlg { get; set; }

    /// <summary>
    /// Progressivo Riga LG (per G)
    /// </summary>
    public int tb_riullg { get; set; }
}
