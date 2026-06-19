using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati aggiuntivi cespiti
/// </summary>
[Table("anaditacs")]
[Index("codditt", Name = "anaditacs_codditt", IsUnique = true)]
public partial class anaditac1
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Gest. cespiti integrata con CG S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string acs_cespint { get; set; } = null!;

    /// <summary>
    /// Gruppo/specie cespiti della ditta
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string acs_gruspedi { get; set; } = null!;

    /// <summary>
    /// Gruppo/specie/punto per manut. e riparazioni
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string acs_codpuman { get; set; } = null!;

    /// <summary>
    /// Prima perc. manutenz. e riparaz.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal acs_percman1 { get; set; }

    /// <summary>
    /// Seconda perc. manutenz. e riparaz.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal acs_percman2 { get; set; }

    /// <summary>
    /// Tipo  ammortamenti per contabilizzazione : C=ammort. civilistici F=ammort. fiscali
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string acs_tipoamcont { get; set; } = null!;
}
