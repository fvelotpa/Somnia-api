using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("tabwfgr")]
public partial class tabwfgr
{
    /// <summary>
    /// Codice del gruppo di lavoro WorkFlow
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string tb_codwfgr { get; set; } = null!;

    /// <summary>
    /// Descrizione del gruppo di lavoro
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_deswfgr { get; set; } = null!;

    /// <summary>
    /// Gruppo Utenti Amministratori
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_admin { get; set; } = null!;
}
