using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi scadenze (parcellazione/scad. di studio)
/// </summary>
[PrimaryKey("codditt", "tb_codtsca")]
[Table("tabtsca")]
public partial class tabtsca
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo scad.
    /// </summary>
    [Key]
    public short tb_codtsca { get; set; }

    /// <summary>
    /// Descrizione tipo scad.
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_destsca { get; set; } = null!;

    /// <summary>
    /// Obbligatoria  : S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obblig { get; set; } = null!;

    /// <summary>
    /// Tipo data. : S=comune C=per cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipodata { get; set; } = null!;

    /// <summary>
    /// Tipo rinnovo 0=no 1 mensile 2=bimestrale 3 trim 4=quadr 5=semestrale 6 =annuale
    /// </summary>
    public short tb_rinnovo { get; set; }

    /// <summary>
    /// n. anni tra le scadenze (solo per scadenze a rinnovo annuale)
    /// </summary>
    public short tb_nanni { get; set; }

    /// <summary>
    /// data scadenza (può essere null se  tipo data = per cliente)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datscad { get; set; }

    /// <summary>
    /// Data partenza (può essere null se  tipo data = per cliente)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datpart { get; set; }

    /// <summary>
    /// Testo per la stampa di circolari
    /// </summary>
    [Unicode(false)]
    public string? tb_testo { get; set; }

    /// <summary>
    /// A carico di : S=studio C=cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_acarico { get; set; } = null!;

    /// <summary>
    /// Importo scadenza
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impscad { get; set; }

    /// <summary>
    /// Cod. ruolo aziendale (tabruaz) a cui la scadenza è associata
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_cruaz { get; set; }

    /// <summary>
    /// Nome file dot per stampa circolari (lo cerca poi in officedir) percorso relativo a officedir
    /// </summary>
    [StringLength(255)]
    public string? tb_nomedoc { get; set; }
}
