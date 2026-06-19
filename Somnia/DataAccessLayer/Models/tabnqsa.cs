using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codnqsa", "codditt")]
[Table("tabnqsa")]
public partial class tabnqsa
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice settore attività utente (per NQANAMATR)
    /// </summary>
    [Key]
    public int tb_codnqsa { get; set; }

    /// <summary>
    /// descr settore attività utente
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string tb_desnqsa { get; set; } = null!;
}
