using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Regole configuratore
/// </summary>
[PrimaryKey("re_codconf", "re_codinsisel", "re_codraggsel", "re_codcasesel", "re_codinsicon", "re_codraggcon", "re_codcasecon", "codditt")]
[Table("regole")]
public partial class regole
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string re_codconf { get; set; } = null!;

    /// <summary>
    /// Cod. insieme selezionato
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string re_codinsisel { get; set; } = null!;

    /// <summary>
    /// Cod. ragg. selezionato
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string re_codraggsel { get; set; } = null!;

    /// <summary>
    /// Cod. Casella selazionata
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string re_codcasesel { get; set; } = null!;

    /// <summary>
    /// Cod. insieme condizionato
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string re_codinsicon { get; set; } = null!;

    /// <summary>
    /// cod. raggr. condizionato
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string re_codraggcon { get; set; } = null!;

    /// <summary>
    /// cod. casella condizionata
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string re_codcasecon { get; set; } = null!;

    /// <summary>
    /// O=obblig. P=proibito (condizione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string re_tipo { get; set; } = null!;

    [ForeignKey("re_codconf, codditt")]
    [InverseProperty("regoles")]
    public virtual tabconf tabconf { get; set; } = null!;
}
