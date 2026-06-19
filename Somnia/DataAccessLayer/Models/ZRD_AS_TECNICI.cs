using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "Tecnico")]
[Table("ZRD_AS_TECNICI")]
public partial class ZRD_AS_TECNICI
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string Tecnico { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string? Note { get; set; }
}
