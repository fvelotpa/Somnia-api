using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "Nome")]
[Table("ZRT_DIRECTORY")]
public partial class ZRT_DIRECTORY
{
    [Key]
    [StringLength(12)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Path { get; set; }

    [Unicode(false)]
    public string? note { get; set; }
}
