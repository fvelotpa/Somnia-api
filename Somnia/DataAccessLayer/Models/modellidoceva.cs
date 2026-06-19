using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "me_codpart", "me_codevad")]
public partial class modellidoceva
{
    /// <summary>
    /// Codice Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Modello da evadere
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string me_codpart { get; set; } = null!;

    /// <summary>
    /// Modello che evade
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string me_codevad { get; set; } = null!;

    /// <summary>
    /// Modello di evasione di default
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string me_default { get; set; } = null!;
}
