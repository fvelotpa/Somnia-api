using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "Tabella", "Indice", "NomeFile", "Revisione")]
[Table("ZRD_D_ARCHIVIO_DOC")]
public partial class ZRD_D_ARCHIVIO_DOC
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string Tabella { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string Indice { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Cartella { get; set; }

    [Unicode(false)]
    public string? PosFile { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data { get; set; }

    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string NomeFile { get; set; } = null!;

    [Key]
    public int Revisione { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }

    [Unicode(false)]
    public string? OCR_Testo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? utente { get; set; }
}
