using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "mn_idgruppo", "mn_riga")]
[Table("movnest")]
public partial class movnest
{
    /// <summary>
    /// Cod. Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id. Gruppo Nesting
    /// </summary>
    [Key]
    public int mn_idgruppo { get; set; }

    /// <summary>
    /// N° Riga pezzo
    /// </summary>
    [Key]
    public int mn_riga { get; set; }

    /// <summary>
    /// selezionata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_selez { get; set; } = null!;

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mn_codart { get; set; } = null!;

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quant { get; set; }

    /// <summary>
    /// Tipo ordine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mn_ortipo { get; set; }

    /// <summary>
    /// Anno O.F.
    /// </summary>
    public short mn_oranno { get; set; }

    /// <summary>
    /// Serie O.F.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mn_orserie { get; set; }

    /// <summary>
    /// Numero O.F.
    /// </summary>
    public int mn_ornum { get; set; }

    /// <summary>
    /// Riga O.F.
    /// </summary>
    public int mn_orriga { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mn_doctipo { get; set; }

    /// <summary>
    /// Anno DDT
    /// </summary>
    public short mn_docanno { get; set; }

    /// <summary>
    /// Serie DDT
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mn_docserie { get; set; }

    /// <summary>
    /// Numero DDT
    /// </summary>
    public int mn_docnum { get; set; }

    /// <summary>
    /// Riga DDT
    /// </summary>
    public int mn_docriga { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    public int mn_commeca { get; set; }
}
