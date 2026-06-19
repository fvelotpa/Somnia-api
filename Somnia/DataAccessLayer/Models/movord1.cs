using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe ordini scontrino
/// </summary>
[PrimaryKey("mos_numdoc", "mos_anno", "mos_serie", "mos_tipork", "mos_riga", "codditt")]
[Table("movords")]
public partial class movord1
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
    public string mos_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mos_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mos_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mos_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int mos_riga { get; set; }

    /// <summary>
    /// flag buono consegna (S=si)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mos_flbc { get; set; } = null!;

    /// <summary>
    /// matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mos_matricx { get; set; }

    /// <summary>
    /// tipo riga :
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mos_tiporiga { get; set; } = null!;

    /// <summary>
    /// esistenza prima
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mos_espri { get; set; }

    /// <summary>
    /// esistenza dopo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mos_esdop { get; set; }

    /// <summary>
    /// taglia (TCO)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? mos_taglia { get; set; }

    /// <summary>
    /// cod. letto : articolo, barcode o codarfo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mos_codletto { get; set; } = null!;

    /// <summary>
    /// tipo cod. letto : A=articolo B=barcode C=codarfo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mos_tipletto { get; set; } = null!;

    /// <summary>
    /// Dest.  taglia (taglie colori)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? mos_destagl { get; set; }

    /// <summary>
    /// indice taglia (taglie colori)
    /// </summary>
    public short mos_indtagl { get; set; }
}
