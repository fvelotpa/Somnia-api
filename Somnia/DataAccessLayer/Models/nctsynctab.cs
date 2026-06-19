using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("nctsynctab")]
public partial class nctsynctab
{
    /// <summary>
    /// Nome della tabella
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string st_tabella { get; set; } = null!;

    /// <summary>
    /// Versione CT nella quale è stata aggiunta la tabella
    /// </summary>
    public long st_versione { get; set; }
}
