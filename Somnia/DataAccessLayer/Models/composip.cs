using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Composizioni artic. configurati (CP3)
/// </summary>
[PrimaryKey("co_codart", "codditt")]
[Table("composip")]
public partial class composip
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// codice articolo configurato (o cod. compresso) -&gt; artico
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string co_codart { get; set; } = null!;

    /// <summary>
    /// Cod. art. neutro
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string co_codconf { get; set; } = null!;

    /// <summary>
    /// codice esteso corrispondente (stringone con root e scelte)
    /// </summary>
    [Unicode(false)]
    public string co_codest { get; set; } = null!;

    [InverseProperty("composip")]
    public virtual ICollection<compchp> compchps { get; set; } = new List<compchp>();
}
