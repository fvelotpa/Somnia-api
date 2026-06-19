using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRT_M_TIPORK")]
public partial class ZRT_M_TIPORK
{
    [Key]
    [StringLength(2)]
    public string tipork { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tabella { get; set; }

    [Unicode(false)]
    public string? note { get; set; }
}
