using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("nctsyncditte")]
public partial class nctsyncditte
{
    /// <summary>
    /// Cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Versione CT nella quale è stata aggiunta la tabella
    /// </summary>
    public long sc_versione { get; set; }
}
