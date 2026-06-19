using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "PN_RIGA", "codditt")]
[Table("TPRINOT")]
public partial class TPRINOT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short PN_RIGA { get; set; }

    public int PN_CONTO { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string PN_ALFPAR { get; set; } = null!;

    public int PN_NUMPAR { get; set; }

    public short PN_ANNPAR { get; set; }

    [Column(TypeName = "money")]
    public decimal PN_DARE { get; set; }

    [Column(TypeName = "money")]
    public decimal PN_AVERE { get; set; }

    public int PN_CONTROP { get; set; }

    [Column(TypeName = "money")]
    public decimal PN_AVEREVA { get; set; }

    [Column(TypeName = "money")]
    public decimal PN_DAREVAL { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? PN_DESCR { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string PN_PARTITE { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string PN_SCADEN { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string PN_FLCI { get; set; } = null!;

    /// <summary>
    /// Data valuta finanziaria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_dtvaluta { get; set; }

    /// <summary>
    /// Dalla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_datini { get; set; }

    /// <summary>
    /// Alla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_datfin { get; set; }

    /// <summary>
    /// Spunta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_spunta { get; set; } = null!;

    /// <summary>
    /// Chiusura estratto conto bancario (N/R/S/Y/Z)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_chiusecb { get; set; } = null!;

    /// <summary>
    /// accetta periodo/date compet
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_accperi { get; set; } = null!;

    /// <summary>
    /// decod. conto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pn_descr1 { get; set; }

    /// <summary>
    /// decod. contropartita
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pn_descontrop { get; set; }

    public short pn_codvalu { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? pn_desvalu { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_cambio { get; set; }

    /// <summary>
    /// dare/avere (utente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_darave { get; set; } = null!;

    /// <summary>
    /// imposrto (relativo a pn_darave)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_importoda { get; set; }

    /// <summary>
    /// importo (relativo a pn_darave) in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_impvalda { get; set; }

    /// <summary>
    /// dare/avere (da caucset)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_daraved { get; set; } = null!;

    /// <summary>
    /// Tipo conto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_tcd { get; set; } = null!;

    /// <summary>
    /// Conto
    /// </summary>
    public int pn_cd { get; set; }

    /// <summary>
    /// Cod mastro
    /// </summary>
    public int pn_mastrod { get; set; }

    /// <summary>
    /// cod Controp
    /// </summary>
    public short pn_ccd { get; set; }

    /// <summary>
    /// descr. riga (da caucset) sola lettura
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pn_desriga { get; set; }

    /// <summary>
    /// aiuto riga (sempre da caucset) sola lettura
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? pn_helpriga { get; set; }

    /// <summary>
    /// conto / mastro Proposto/Obbligatorio (M=obb. mastro, conto proposto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_propobb { get; set; } = null!;

    /// <summary>
    /// test su segno (da anagra) 0= non controlla, 1=dare, obblig. 2=avere, obblig)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_cksegno { get; set; } = null!;

    /// <summary>
    /// riga della impostazione causale (=cod. mov. base)
    /// </summary>
    public short pn_csriga { get; set; }

    /// <summary>
    /// Tipo mov. incassi/pagamenti (0=non int 1=Reg.inc.+ 2=reg.inc- 3=reg.pagam.+ 4=reg.pagam.-)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_movincp { get; set; } = null!;

    /// <summary>
    /// Tipo mov. in registro cron. (0=non int 1=Cassa 2=banca 3=terzi/cassa 4=terzi/banca 5=Reddito 6=Cassa a banca 7=fatt. non inc. 8=nota accr. storno fattura)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_movcron { get; set; } = null!;

    /// <summary>
    /// Descr. per L.G. e partitari
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pn_descauc { get; set; }

    /// <summary>
    /// Codice per studi di settore
    /// </summary>
    public short pn_codstsa { get; set; }

    /// <summary>
    /// Tipo operatività (0=1 volta, 2=fino a residuo uguale a 0, 3=fino a richeista cambio sequenza)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_tipoop { get; set; } = null!;

    /// <summary>
    /// Automatismo composiz. descr. supp. (0=nessuno, 1=data e n. documento 2= data ndoc e descr. 1.a controp 3=desc. 1.a controp.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_autdescau { get; set; } = null!;

    /// <summary>
    /// Automatismo proposta importo (0=nessuno, 11-30 totalizzatori relativi 1=tot imponibile 2=tot imposta 3=seq. precedente 4=iva detr. 5 =iva indetr. 6=impon.detr. 7=impon.non detr. 8  9 10=rit. d&apos;acc. 11=enasarco 12=contrib.c.pe)
    /// </summary>
    public short pn_autimp { get; set; }

    /// <summary>
    /// incrementa totalizzatore  (0=nessuno, 11-30 totalizzatori relativi .)
    /// </summary>
    public short pn_incrtot1 { get; set; }

    /// <summary>
    /// incrementa totalizzatore  (0=nessuno, 11-30 totalizzatori relativi .)
    /// </summary>
    public short pn_incrtot2 { get; set; }

    /// <summary>
    /// Automatismo proposta contropartita (0=nessuno,  &gt;0 = riga precedente (del cod. mov. base) -1 = prima riga -2=riga precedente)
    /// </summary>
    public short pn_autcontr { get; set; }

    /// <summary>
    /// Ordinamento
    /// </summary>
    public short pn_order { get; set; }

    /// <summary>
    /// Proposta importo: stesso segno del totalizz/importo calcolato ? S/N  (opera con cs_autimp &lt;&gt;0)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_autimpss { get; set; } = null!;

    /// <summary>
    /// descr.  sede/attività per studi di settore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pn_descss { get; set; }

    /// <summary>
    /// conto del ricavo/costo relae, associato alle righe con conto costo/ricavo sospeso (prof)
    /// </summary>
    public int pn_contodef { get; set; }

    /// <summary>
    /// Tipo mov. ritenute/prof. (0=normale 1=documento 2= incasso/pag 3=doc+inc/pag 4=vers. ritenuta 5=nota accr. storno fatt) (da caucset)
    /// </summary>
    public short pn_tipmovr { get; set; }

    /// <summary>
    /// Tipo mov. cespiti (0=non interessa 1=agg cespiti) (da caucset)
    /// </summary>
    public short pn_tipmovc { get; set; }

    /// <summary>
    /// Collegato al conto costi/ricavi sospesi (professionisti)? : N=no S=si (da anagra)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_sosppr { get; set; } = null!;

    /// <summary>
    /// Importo proposto non modoficabile S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_impnonm { get; set; } = null!;

    /// <summary>
    /// Automatismo proposta conto (0=conto o controp. indicato, se indicato -1 quello associato al cli/forn della prima riga, 1-20 quello inserito alla sequenza 1-20 )
    /// </summary>
    public short pn_autconto { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: estremi della fattura agganciata per incasso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pn_ieddatregr { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: estremi della fattura agganciata per incasso
    /// </summary>
    public int pn_iednumregr { get; set; }

    /// <summary>
    /// Iva ad esegibilità differita: estremi della fattura agganciata per incasso
    /// </summary>
    public int pn_iedrigaregr { get; set; }

    /// <summary>
    /// Anno dich. di intento
    /// </summary>
    public short pn_dianno { get; set; }

    /// <summary>
    /// Numero dich. di intento
    /// </summary>
    public int pn_dinumero { get; set; }
}
