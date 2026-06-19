using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testata regole e-mail
/// </summary>
[Table("tabreem")]
[Index("tb_email", Name = "tabreem_tb_email")]
public partial class tabreem
{
    /// <summary>
    /// Codice regola
    /// </summary>
    [Key]
    public short tb_codreem { get; set; }

    /// <summary>
    /// Descrizione regola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desreem { get; set; }

    /// <summary>
    /// Tipo di regola (se per posta in Ingresso o posta in Uscita)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tb_tipork { get; set; }

    /// <summary>
    /// Indirizzo e-mail al quale applicare la regola
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string tb_email { get; set; } = null!;
}
