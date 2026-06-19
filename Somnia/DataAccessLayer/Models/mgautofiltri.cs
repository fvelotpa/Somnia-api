using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Filtri attivazione magazzino automatico
/// </summary>
[PrimaryKey("codditt", "mcd_mgauto", "mcd_magint", "mcd_tipork", "mcd_serie", "mcd_tipobf")]
[Table("mgautofiltri")]
public partial class mgautofiltri
{
    /// <summary>
    /// Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Magazzino modula
    /// </summary>
    [Key]
    public short mcd_mgauto { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mcd_tipork { get; set; } = null!;

    /// <summary>
    /// Serie documento (* = tutte)
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mcd_serie { get; set; } = null!;

    /// <summary>
    /// Filtro tipo bolla fattura (0= tutti)
    /// </summary>
    [Key]
    public short mcd_tipobf { get; set; }

    /// <summary>
    /// Magazzino interno (0 = tutti)
    /// </summary>
    [Key]
    public short mcd_magint { get; set; }

    /// <summary>
    /// Da data inizio invio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mcd_dadata { get; set; }

    /// <summary>
    /// Invio automatico al magazzino automatico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mcd_autoinvio { get; set; } = null!;

    /// <summary>
    /// Tipo movimento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mcd_tipomov { get; set; } = null!;
}
