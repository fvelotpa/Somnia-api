using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codseco")]
[Table("tabseco")]
public partial class tabseco
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice sezionale contabile
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codseco { get; set; } = null!;

    /// <summary>
    /// Descrizione sezionale contabile
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_desseco { get; set; } = null!;

    /// <summary>
    /// Colore sezionale (per intestazione programmi)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string tb_color { get; set; } = null!;
}
