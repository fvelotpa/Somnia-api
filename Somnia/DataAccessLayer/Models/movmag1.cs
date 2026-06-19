using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe documenti di carico/scarico scontrino
/// </summary>
[PrimaryKey("mms_numdoc", "mms_anno", "mms_serie", "mms_tipork", "mms_riga", "codditt")]
[Table("movmags")]
public partial class movmag1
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
    public string mms_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mms_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mms_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mms_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int mms_riga { get; set; }

    /// <summary>
    /// flag buono consegna (S=si)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mms_flbc { get; set; } = null!;

    /// <summary>
    /// matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? mms_matricx { get; set; }

    /// <summary>
    /// tipo riga : blank = articolo A=abbuono S=sconto Z = subtotale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mms_tiporiga { get; set; } = null!;

    /// <summary>
    /// esistenza prima
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mms_espri { get; set; }

    /// <summary>
    /// esistenza dopo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mms_esdop { get; set; }

    /// <summary>
    /// taglia (TCO)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? mms_taglia { get; set; }

    /// <summary>
    /// cod. letto : articolo, barcode o codarfo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mms_codletto { get; set; } = null!;

    /// <summary>
    /// tipo cod. letto : A=articolo B=barcode C=codarfo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mms_tipletto { get; set; } = null!;

    /// <summary>
    /// Dest.  taglia (taglie colori)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? mms_destagl { get; set; }

    /// <summary>
    /// indice taglia (taglie colori)
    /// </summary>
    public short mms_indtagl { get; set; }
}
