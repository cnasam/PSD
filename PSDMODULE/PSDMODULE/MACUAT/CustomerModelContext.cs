using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using PSDMODULE.Model;
using PSDMODULE.Model46;
using PSDMODULE.PSDModelClass;

namespace PSDMODULE.MACUAT
{
    public partial class CustomerModelContext : DbContext
    {
        
        public CustomerModelContext()
        {
            //its a constructor name same as CustomerModelContext//
        }

        public CustomerModelContext(DbContextOptions<CustomerModelContext> options)
            : base(options)
        {
            //constructor loading
        }
        //dbset of whole tables//

        public virtual DbSet<BranchMaster> BranchMasters { get; set; } = null!;
        public virtual DbSet<Customer> Customers { get; set; } = null!;
        public virtual DbSet<CustomerDetail> CustomerDetails { get; set; } = null!;
        public virtual DbSet<IntTfr> IntTfrs { get; set; } = null!;
        public virtual DbSet<DepmAll> DepmAlls { get; set; } = null!;
        public virtual DbSet<NeftCustomer> NeftCustomers { get; set; } = null!;
        public virtual DbSet<DistrictMaster> DistrictMasters { get; set; } = null!;
        public virtual DbSet<PostMaster> PostMasters { get; set; } = null!;
        public virtual DbSet<StateMaster> StateMasters { get; set; } = null!;
        public virtual DbSet<CountryDtl> CountryDtls { get; set; } = null!;
        public virtual DbSet<TdsRate> TdsRates { get; set; } = null!;
        public virtual DbSet<Identity> Identities { get; set; } = null!;
        public virtual DbSet<IdentityDtl> IdentityDtls { get; set; } = null!;
       public virtual DbSet<TransactionDetail> TransactionDetails { get; set; } = null!;
        public virtual DbSet<EmployeeMaster> EmployeeMasters { get; set; }
        public virtual DbSet<BranchMailDatum> BranchMailData { get; set; } = null!;
        public virtual DbSet<StandinginstMst> StandinginstMsts { get; set; } = null!;
        public virtual DbSet<TblStandingMakercheck> TblStandingMakerchecks { get; set; } = null!;

        public virtual DbSet<StandinginstMstHistoryNew> StandinginstMstHistoryNews { get; set; } = null!;
        public virtual DbSet<TblStandingMakercheckHi> TblStandingMakercheckHis { get; set; } = null!;

        public virtual DbSet<StandingInstruction> StandingInstructions { get; set; } = null!;
        public virtual DbSet<PbonlineWithdrawaldetail> PbonlineWithdrawaldetails { get; set; } = null!;




        private const string SecurityKey = "ComplexKeyHere_12121";


        //public string EncryptPlainTextToCipherText(string PlainText)

        //{
        //    //EncryptPlainTextToCipherText used to encrypt the text//
        //    byte[] toEncryptedArray = UTF8Encoding.UTF8.GetBytes(PlainText);

        //    MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();

        //    byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));

        //    objMD5CryptoService.Clear();

        //    var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

        //    objTripleDESCryptoService.Key = securityKeyArray;

        //    objTripleDESCryptoService.Mode = CipherMode.ECB;

        //    objTripleDESCryptoService.Padding = PaddingMode.PKCS7;


        //    var objCrytpoTransform = objTripleDESCryptoService.CreateEncryptor();

        //    byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptedArray, 0, toEncryptedArray.Length);
        //    objTripleDESCryptoService.Clear();
        //    return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        //}


        //public string DecryptCipherTextToPlainText(string CipherText)
        //{
        //    //DecryptCipherTextToPlainText used to decrypt the text//

        //    byte[] toEncryptArray = Convert.FromBase64String(CipherText);
        //    MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();


        //    byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
        //    objMD5CryptoService.Clear();

        //    var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

        //    objTripleDESCryptoService.Key = securityKeyArray;

        //    objTripleDESCryptoService.Mode = CipherMode.ECB;

        //    objTripleDESCryptoService.Padding = PaddingMode.PKCS7;

        //    var objCrytpoTransform = objTripleDESCryptoService.CreateDecryptor();

        //    byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        //    objTripleDESCryptoService.Clear();


        //    return UTF8Encoding.UTF8.GetString(resultArray);
        //}


        //cast
        public static string decrypt(string ciphertext)
        {
            string key = System.Configuration.ConfigurationManager.AppSettings["decryptkey"];
            //string key = System.Configuration.ConfigurationManager.AppSettings["decryptkey"];
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = new byte[16]; // IV for AES CBC mode must be 16 bytes
            byte[] ciphertextBytes = Convert.FromBase64String(ciphertext);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                byte[] decryptedBytes;
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(ciphertextBytes, 0, ciphertextBytes.Length);
                    }
                    decryptedBytes = ms.ToArray();
                }

                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }



        public static string EncryptAES(string plainText)
        {
            string key = System.Configuration.ConfigurationManager.AppSettings["decryptkey"];
            // Convert key to bytes
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] iv = new byte[16];

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;


                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                byte[] plaintextBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes;
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(plaintextBytes, 0, plaintextBytes.Length);
                    }
                    encryptedBytes = ms.ToArray();
                }
                return Convert.ToBase64String(encryptedBytes);
            }

        }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder including the configuration of specific db//

            var A4 = Macom.Vault.Lib.Mvault.GetSecret("GCP_POSTGREMACTECH_DB_CONNECTION");

           // var decryptedText = DecryptCipherTextToPlainText(A4);

            var decryptedText = decrypt(A4);


            optionsBuilder.UseNpgsql("@\"" + decryptedText + "\"");
            optionsBuilder.UseNpgsql(decryptedText);

            // optionsBuilder.UseNpgsql(decryptedText, options => options.UseOracleSQLCompatibility("11"));
            optionsBuilder.EnableSensitiveDataLogging();




        }

        //the schema and table structure defined in OnModelCreating//

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.HasDefaultSchema("MACTECH");
            modelBuilder.HasPostgresExtension("google_columnar_engine")
              .HasPostgresExtension("google_db_advisor")
              .HasPostgresExtension("hypopg");


            
            modelBuilder.Entity<StandingInstruction>(entity =>
            {
                //table structure of StandingInstruction//

                entity.HasNoKey();

                entity.ToTable("standing_instruction");

                entity.Property(e => e.DocId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("doc_id");

                entity.Property(e => e.Status)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("status");

                entity.Property(e => e.StndAmt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("stnd_amt");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("tra_dt");

                entity.Property(e => e.TransDt)
                    .HasColumnType("DATE")
                    .HasColumnName("trans_dt");

                entity.Property(e => e.TransTo)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("trans_to");
            });

          


            modelBuilder.Entity<PbonlineWithdrawaldetail>(entity =>
            {
                //table structure of PbonlineWithdrawaldetail//
                entity.HasNoKey();

                entity.ToTable("pbonline_withdrawaldetail");

                entity.HasIndex(e => e.TransactionReferenceNo, "I_PBONLINE_WITHDRAWAL_1");

                entity.Property(e => e.Amount)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("amount");

                entity.Property(e => e.AppFlg)
                    .HasPrecision(1)
                    .HasColumnName("app_flg")
                    .HasDefaultValueSql("1");

                entity.Property(e => e.Bank)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("bank");

                entity.Property(e => e.BeneficiaryAccountno)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("beneficiary_accountno");

                entity.Property(e => e.BeneficiaryMmid)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("beneficiary_mmid");

                entity.Property(e => e.BeneficiaryMobileno)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("beneficiary_mobileno");

                entity.Property(e => e.BeneficiaryName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("beneficiary_name");

                entity.Property(e => e.BrTransid)
                    .HasPrecision(10)
                    .HasColumnName("br_transid")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Charge)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("charge");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.DebitAccountNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("debit_account_no");

                entity.Property(e => e.DebitNarration)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("debit_narration");

                entity.Property(e => e.DocId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("doc_id");

                entity.Property(e => e.FileName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("file_name");

                entity.Property(e => e.HoTransid)
                    .HasPrecision(10)
                    .HasColumnName("ho_transid")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.IfscCode)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("ifsc_code");

                entity.Property(e => e.InitialStatus)
                    .HasPrecision(2)
                    .HasColumnName("initial_status");

                entity.Property(e => e.ModuleId)
                    .HasPrecision(2)
                    .HasColumnName("module_id");

                entity.Property(e => e.Reason)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("reason");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("remarks");

                entity.Property(e => e.SequenceNo)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("sequence_no");

                entity.Property(e => e.ServiceTax)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("service_tax");

                entity.Property(e => e.Status)
                    .HasPrecision(2)
                    .HasColumnName("status");

                entity.Property(e => e.StatusCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("status_code");

                entity.Property(e => e.SubStatusCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("sub_status_code");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("tra_dt");

                entity.Property(e => e.TraFlag)
                    .HasPrecision(1)
                    .HasColumnName("tra_flag");

                entity.Property(e => e.TransactionReferenceNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("transaction_reference_no");

                entity.Property(e => e.TransactionTime)
                    .HasColumnType("DATE")
                    .HasColumnName("transaction_time");

                entity.Property(e => e.XmlString)
                    .IsUnicode(false)
                    .HasColumnName("xml_string");
            });
           


            modelBuilder.Entity<DepmAll>(entity =>
            {
                //view structure of DepmAll//
                entity.HasNoKey();

                entity.ToView("depm_all", "mactech");

                entity.Property(e => e.BranchId).HasColumnName("branch_id");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .HasColumnName("cust_id");

                entity.Property(e => e.CustName)
                    .HasMaxLength(40)
                    .HasColumnName("cust_name");

                entity.Property(e => e.DepositAmt)
                    .HasPrecision(12, 2)
                    .HasColumnName("deposit_amt");

                entity.Property(e => e.DepositDate)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("deposit_date");

                entity.Property(e => e.DepositId)
                    .HasMaxLength(16)
                    .HasColumnName("deposit_id");

                entity.Property(e => e.DepositType)
                    .HasMaxLength(2)
                    .HasColumnName("deposit_type")
                    .IsFixedLength();

                entity.Property(e => e.FinInterest)
                    .HasPrecision(15, 2)
                    .HasColumnName("fin_interest");

                entity.Property(e => e.ModuleId).HasColumnName("module_id");

                entity.Property(e => e.StatusId).HasColumnName("status_id");

                entity.Property(e => e.TdsCode).HasColumnName("tds_code");

                entity.Property(e => e.TdsStatus).HasColumnName("tds_status");
            });

            

            modelBuilder.Entity<IntTfr>(entity =>
            {
                //table structure of IntTfr//
                entity.HasNoKey();

                entity.ToView("int_tfr", "mactech");

                entity.Property(e => e.Amount)
                    .HasPrecision(12, 2)
                    .HasColumnName("amount");

                entity.Property(e => e.ChangedDt)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("changed_dt");

                entity.Property(e => e.DocId)
                    .HasMaxLength(16)
                    .HasColumnName("doc_id");

                entity.Property(e => e.StandDt)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("stand_dt");

                entity.Property(e => e.ToBranch).HasColumnName("to_branch");

                entity.Property(e => e.TrId)
                    .HasMaxLength(20)
                    .HasColumnName("tr_id");

                entity.Property(e => e.TrModid).HasColumnName("tr_modid");

                entity.Property(e => e.TransferInstr)
                    .HasMaxLength(200)
                    .HasColumnName("transfer_instr");
            });

            


            modelBuilder.Entity<Customer>(entity =>
            {
                //table structure of Customer//

                entity.HasKey(e => e.CustId)
                    .HasName("p_customer");

                entity.ToTable("customer");

                entity.HasIndex(e => new { e.BranchId, e.Name }, "CUSTOMER_IDX$$_2D010002");

                entity.HasIndex(e => new { e.BranchId, e.FirmId, e.Name }, "CUSTOMER_IDX$$_2D010003");

                entity.HasIndex(e => e.BranchId, "I_CUSTOMER");

                entity.HasIndex(e => e.FirmId, "I_CUSTOMER1");

                entity.HasIndex(e => e.Name, "N_CUSTOMER");

                entity.HasIndex(e => e.Phone1, "P_PHONE1");

                entity.HasIndex(e => e.Phone2, "P_PHONE2");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.AltHouseName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("alt_house_name");

                entity.Property(e => e.AltLocality)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("alt_locality");

                entity.Property(e => e.AltPinSerial)
                    .HasPrecision(7)
                    .HasColumnName("alt_pin_serial");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("branch_id");

                entity.Property(e => e.CardNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("card_no");

                entity.Property(e => e.CountryId)
                    .HasPrecision(4)
                    .HasColumnName("country_id");

                entity.Property(e => e.CustName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("cust_name");

                entity.Property(e => e.FatHus)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("fat_hus");

                entity.Property(e => e.FatHusPre)
                    .HasColumnType("NUMBER")
                    .HasColumnName("fat_hus_pre");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("firm_id");

                entity.Property(e => e.ForsFlag)
                    .HasColumnType("NUMBER")
                    .HasColumnName("fors_flag");

                entity.Property(e => e.HouseName)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("house_name");

                entity.Property(e => e.LandMark)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("land_mark");

                entity.Property(e => e.LastModiDate)
                    .HasColumnType("DATE")
                    .HasColumnName("last_modi_date");

                entity.Property(e => e.Locality)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("locality");

                entity.Property(e => e.MaritalStatus)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("marital_status")
                    .IsFixedLength();

                entity.Property(e => e.MothersName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("mothers_name");

                entity.Property(e => e.Name)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("name");

                entity.Property(e => e.NamePre)
                    .HasPrecision(1)
                    .HasColumnName("name_pre");

                entity.Property(e => e.PhonModStatus)
                    .HasPrecision(5)
                    .HasColumnName("phon_mod_status")
                    .HasDefaultValueSql("0\n\n");

                entity.Property(e => e.Phone1)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("phone1");

                entity.Property(e => e.Phone2)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("phone2");

                entity.Property(e => e.Phone3)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("phone3");

                entity.Property(e => e.PinSerial)
                    .HasPrecision(7)
                    .HasColumnName("pin_serial");

                entity.Property(e => e.PsdNo)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("psd_no");

                entity.Property(e => e.SancationBy)
                    .HasPrecision(6)
                    .HasColumnName("sancation_by");

                entity.Property(e => e.ShareNo)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("share_no");

                entity.Property(e => e.Sharecount)
                    .HasPrecision(3)
                    .HasColumnName("sharecount");

                entity.Property(e => e.SpouseName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("spouse_name");

                entity.Property(e => e.SpousePre)
                    .HasColumnType("NUMBER")
                    .HasColumnName("spouse_pre");

                entity.Property(e => e.Street)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("street");
            });
           


            modelBuilder.Entity<BranchMaster>(entity =>
            {
                //table structure of BranchMaster//
                entity.HasKey(e => e.BranchId)
                    .HasName("p_branch_master");

                entity.ToTable("branch_master");

                entity.HasIndex(e => e.FirmId, "I_BRANCH_MASTER_1");

                entity.Property(e => e.BranchId)
                    .HasPrecision(5)
                    .ValueGeneratedNever()
                    .HasColumnName("branch_id");

                entity.Property(e => e.BranchAbbr)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("branch_abbr");

                entity.Property(e => e.BranchAdd1)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("branch_add1");

                entity.Property(e => e.BranchAdd2)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("branch_add2");

                entity.Property(e => e.BranchAdd3)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("branch_add3");

                entity.Property(e => e.BranchAdd4)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("branch_add4");

                entity.Property(e => e.BranchAdd5)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("branch_add5");

                entity.Property(e => e.BranchAddr)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("branch_addr");

                entity.Property(e => e.BranchCode)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("branch_code");

                entity.Property(e => e.BranchName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("branch_name");

                entity.Property(e => e.BranchNo)
                    .HasPrecision(5)
                    .HasColumnName("branch_no");

                entity.Property(e => e.DistrictId)
                    .HasPrecision(5)
                    .HasColumnName("district_id");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("firm_id");

                entity.Property(e => e.InaugurationDt)
                    .HasColumnType("DATE")
                    .HasColumnName("inauguration_dt");

                entity.Property(e => e.IntWaiverApprd)
                    .HasPrecision(1)
                    .HasColumnName("int_waiver_apprd")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.LocalBody)
                    .HasPrecision(1)
                    .HasColumnName("local_body");

                entity.Property(e => e.Phone1)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("phone1");

                entity.Property(e => e.Phone2)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("phone2");

                entity.Property(e => e.Pincode)
                    .HasPrecision(7)
                    .HasColumnName("pincode");

                entity.Property(e => e.RegionId)
                    .HasPrecision(2)
                    .HasColumnName("region_id");

                entity.Property(e => e.StateId)
                    .HasPrecision(3)
                    .HasColumnName("state_id");

                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("status_id");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("tra_dt");

                entity.Property(e => e.UptoDate)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("upto_date")
                    .IsFixedLength();
            });

           

            modelBuilder.Entity<CustomerDetail>(entity =>
            {
                //table structure of CustomerDetail//
                entity.HasKey(e => e.CustId)
                    .HasName("p_customer_detail");

                entity.ToTable("customer_detail");

                entity.HasIndex(e => e.Pan, "IDX_CUSTOMER_DETAIL");

                entity.HasIndex(e => e.RegDate, "IX_CUSTOMER_DETAIL");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.Age)
                    .HasPrecision(3)
                    .HasColumnName("age");

                entity.Property(e => e.Caste)
                    .HasPrecision(2)
                    .HasColumnName("caste");

                entity.Property(e => e.CerExpDate)
                    .HasColumnType("DATE")
                    .HasColumnName("cer_exp_date");

                entity.Property(e => e.Citizen)
                    .HasPrecision(2)
                    .HasColumnName("citizen");

                entity.Property(e => e.CountryId)
                    .HasPrecision(2)
                    .HasColumnName("country_id");

                entity.Property(e => e.CustType)
                    .HasPrecision(2)
                    .HasColumnName("cust_type");

                entity.Property(e => e.DateOfBirth)
                    .HasColumnType("DATE")
                    .HasColumnName("date_of_birth");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("email_id");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(6)
                    .HasColumnName("emp_code");

                entity.Property(e => e.Gender)
                    .HasPrecision(2)
                    .HasColumnName("gender");

                entity.Property(e => e.GlEnhance)
                    .HasPrecision(2)
                    .HasColumnName("gl_enhance");

                entity.Property(e => e.GstType)
                    .HasPrecision(1)
                    .HasColumnName("gst_type");

                entity.Property(e => e.Gstin)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("gstin");

                entity.Property(e => e.GuardianName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("guardian_name");

                entity.Property(e => e.LandCerNo)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("land_cer_no");

                entity.Property(e => e.LandCertId)
                    .HasPrecision(3)
                    .HasColumnName("land_cert_id");

                entity.Property(e => e.LandDtls)
                    .HasPrecision(2)
                    .HasColumnName("land_dtls");

                entity.Property(e => e.MaritalStatus)
                    .HasPrecision(2)
                    .HasColumnName("marital_status");

                entity.Property(e => e.NumFchild)
                    .HasPrecision(2)
                    .HasColumnName("num_fchild");

                entity.Property(e => e.NumMchild)
                    .HasPrecision(2)
                    .HasColumnName("num_mchild");

                entity.Property(e => e.OccupationId)
                    .HasPrecision(2)
                    .HasColumnName("occupation_id");

                entity.Property(e => e.OfficialEmailId)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("official_email_id");

                entity.Property(e => e.Pan)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("pan");

                entity.Property(e => e.PassportNo)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("passport_no");

                entity.Property(e => e.PhotoPath)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("photo_path");

                entity.Property(e => e.Purposeofloan)
                    .HasPrecision(2)
                    .HasColumnName("purposeofloan");

                entity.Property(e => e.RegDate)
                    .HasColumnType("DATE")
                    .HasColumnName("reg_date");

                entity.Property(e => e.Religion)
                    .HasPrecision(2)
                    .HasColumnName("religion");

                entity.Property(e => e.XplusStatus)
                    .HasPrecision(1)
                    .HasColumnName("xplus_status")
                    .HasDefaultValueSql("0");
            });


            

            modelBuilder.Entity<NeftCustomer>(entity =>
            {
                //table structure of NeftCustomer//
                entity.HasNoKey();

                entity.ToTable("neft_customer");

                entity.HasIndex(e => e.CustId, "U_NEFT_CUSTOMER")
                    .IsUnique();

                entity.HasIndex(e => new { e.Moduleid, e.CustRefId }, "U_NEFT_CUSTOMER1")
                    .IsUnique();

                entity.Property(e => e.AccType)
                    .HasPrecision(2)
                    .HasColumnName("acc_type");

                entity.Property(e => e.AttachmentType)
                    .HasColumnType("NUMBER")
                    .HasColumnName("attachment_type");

                entity.Property(e => e.BankId)
                    .HasPrecision(5)
                    .HasColumnName("bank_id");

                entity.Property(e => e.BeneficiaryAccount)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("beneficiary_account");

                entity.Property(e => e.BeneficiaryBranch)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("beneficiary_branch");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("branch_id");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.CustName)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("cust_name");

                entity.Property(e => e.CustRefId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_ref_id");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("firm_id");

                entity.Property(e => e.IdProof)
                    .HasColumnType("BLOB")
                    .HasColumnName("id_proof");

                entity.Property(e => e.IfscCode)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("ifsc_code");

                entity.Property(e => e.MobileNumber)
                    .HasPrecision(13)
                    .HasColumnName("mobile_number");

                entity.Property(e => e.ModifyDt)
                    .HasColumnType("DATE")
                    .HasColumnName("modify_dt");

                entity.Property(e => e.Moduleid)
                    .HasPrecision(3)
                    .HasColumnName("moduleid");

                entity.Property(e => e.ReasonPhone)
                    .HasMaxLength(300)
                    .IsUnicode(false)
                    .HasColumnName("reason_phone");

                entity.Property(e => e.RejectReason)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("reject_reason");

                entity.Property(e => e.Status)
                    .HasPrecision(1)
                    .HasColumnName("status");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("tra_dt");

                entity.Property(e => e.UserId)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("user_id");

                entity.Property(e => e.VerifiedBy)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("verified_by");

                entity.Property(e => e.VerifiedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("verified_dt");

                entity.Property(e => e.VerifyStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("verify_status")
                    .IsFixedLength();
            });
            

            modelBuilder.Entity<DistrictMaster>(entity =>
            {
                //table structure of DistrictMaster//
                entity.HasNoKey();

                entity.ToTable("district_master");

                entity.HasIndex(e => e.DistrictId, "P_DISTRICT_ID")
                    .IsUnique();

                entity.Property(e => e.DistrictId)
                    .HasPrecision(5)
                    .HasColumnName("district_id");

                entity.Property(e => e.DistrictName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("district_name");

                entity.Property(e => e.StateId)
                    .HasPrecision(2)
                    .HasColumnName("state_id");
            });

           


            modelBuilder.Entity<PostMaster>(entity =>
            {
                //table structure of PostMaster//
                
                entity.HasKey(e => e.SrNumber)
                    .HasName("p_post_master");

                entity.ToTable("post_master");

                entity.HasIndex(e => e.DistrictId, "I_POST_MASTER");

                entity.Property(e => e.SrNumber)
                    .HasPrecision(7)
                    .ValueGeneratedNever()
                    .HasColumnName("sr_number");

                entity.Property(e => e.DistrictId)
                    .HasPrecision(5)
                    .HasColumnName("district_id");

                entity.Property(e => e.PinCode)
                    .HasPrecision(6)
                    .HasColumnName("pin_code");

                entity.Property(e => e.PostOffice)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("post_office");
            });
           


            modelBuilder.Entity<StateMaster>(entity =>
            {
                //table structure of StateMaster//
                entity.HasNoKey();

                entity.ToTable("state_master");

                entity.HasIndex(e => e.StateId, "IDX$$_00010013");

                entity.Property(e => e.CountryId)
                    .HasPrecision(5)
                    .HasColumnName("country_id");

                entity.Property(e => e.StateAbbr)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("state_abbr");

                entity.Property(e => e.StateCode)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("state_code")
                    .HasDefaultValueSql("NULL")
                    .IsFixedLength();

                entity.Property(e => e.StateId)
                    .HasPrecision(2)
                    .HasColumnName("state_id");

                entity.Property(e => e.StateName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("state_name");
            });

           

            modelBuilder.Entity<TdsRate>(entity =>
            {
                //table structure of TdsRate//
                entity.HasNoKey();

                entity.ToTable("tds_rate");

                entity.Property(e => e.CategoryId)
                    .HasPrecision(2)
                    .HasColumnName("category_id");

                entity.Property(e => e.DepTyp)
                    .HasPrecision(1)
                    .HasColumnName("dep_typ");

                entity.Property(e => e.Description)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("description");

                entity.Property(e => e.FromDate)
                    .HasColumnType("DATE")
                    .HasColumnName("from_date");

                entity.Property(e => e.SurCharge)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("sur_charge");

                entity.Property(e => e.TdsRate1)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("tds_rate");

                entity.Property(e => e.ToDt)
                    .HasColumnType("DATE")
                    .HasColumnName("to_dt");

                entity.Property(e => e.TypeId)
                    .HasPrecision(3)
                    .HasColumnName("type_id");
            });

            

            modelBuilder.Entity<CountryDtl>(entity =>
            {
                //table structure of CountryDtl

                entity.HasNoKey();

                entity.ToTable("country_dtl");

                entity.Property(e => e.CountryId)
                    .HasPrecision(3)
                    .HasColumnName("country_id");

                entity.Property(e => e.CountryName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("country_name");
            });
            

            modelBuilder.Entity<Identity>(entity =>
            {
                //table structure of Identity
                entity.HasNoKey();

                entity.ToTable("identity");

                entity.Property(e => e.IdentityId)
                    .HasPrecision(3)
                    .HasColumnName("identity_id");

                entity.Property(e => e.IdentityName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("identity_name");

                entity.Property(e => e.Status)
                    .HasPrecision(1)
                    .HasColumnName("status")
                    .HasDefaultValueSql("0");
            });
           

            modelBuilder.Entity<IdentityDtl>(entity =>
            {
                //table structure of IdentityDtl
                entity.HasKey(e => e.CustId)
                    .HasName("p_identity_dtl");

                entity.ToTable("identity_dtl");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.AddressProof)
                    .HasPrecision(2)
                    .HasColumnName("address_proof");

                entity.Property(e => e.Descr)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("descr");

                entity.Property(e => e.ExpDt)
                    .HasColumnType("DATE")
                    .HasColumnName("exp_dt");

                entity.Property(e => e.ExserviceStatus)
                    .HasPrecision(1)
                    .HasColumnName("exservice_status");

                entity.Property(e => e.IdNumber)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("id_number");

                entity.Property(e => e.IdentityId)
                    .HasPrecision(3)
                    .HasColumnName("identity_id");

                entity.Property(e => e.IssueDt)
                    .HasColumnType("DATE")
                    .HasColumnName("issue_dt");

                entity.Property(e => e.IssuePlce)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("issue_plce");

                entity.Property(e => e.Kycof)
                    .HasPrecision(2)
                    .HasColumnName("kycof");

                entity.Property(e => e.ModiUser)
                    .HasPrecision(6)
                    .HasColumnName("modi_user");

                entity.Property(e => e.PensionOrder)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("pension_order");
            });



           

            modelBuilder.Entity<TransactionDetail>(entity =>
            {
                //table structure of TransactionDetail
                entity.HasNoKey();

                entity.ToTable("transaction_detail");

                entity.HasIndex(e => new { e.RefId, e.AccountNo }, "IDX$$_00010021");

                entity.HasIndex(e => new { e.AccountNo, e.Descr, e.BranchId }, "IDX$$_00010071");

                entity.HasIndex(e => new { e.FirmId, e.BranchId, e.TransId }, "I_BRID");

                entity.HasIndex(e => e.ModuleId, "TRANSACTION_DET_IDX$$_2D010000");

                entity.Property(e => e.AccountNo)
                    .HasPrecision(6)
                    .HasColumnName("account_no");

                entity.Property(e => e.Amount)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("amount");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("branch_id");

                entity.Property(e => e.ContraNo)
                    .HasPrecision(6)
                    .HasColumnName("contra_no");

                entity.Property(e => e.Descr)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("descr");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("firm_id");

                entity.Property(e => e.ModuleId)
                    .HasPrecision(2)
                    .HasColumnName("module_id");

                entity.Property(e => e.Narration)
                    .HasMaxLength(175)
                    .IsUnicode(false)
                    .HasColumnName("narration");

                entity.Property(e => e.PayMode)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("pay_mode")
                    .IsFixedLength();

                entity.Property(e => e.RefId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("ref_id");

                entity.Property(e => e.SegmentId)
                    .HasPrecision(3)
                    .HasColumnName("segment_id")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("tra_dt");

                entity.Property(e => e.TransId)
                    .HasPrecision(8)
                    .HasColumnName("trans_id");

                entity.Property(e => e.Transno)
                    .HasPrecision(8)
                    .HasColumnName("transno");

                entity.Property(e => e.Type)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("type")
                    .IsFixedLength();

                entity.Property(e => e.UserId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("user_id");

                entity.Property(e => e.ValueDt)
                    .HasColumnType("DATE")
                    .HasColumnName("value_dt");
            });



          


            modelBuilder.Entity<EmployeeMaster>(entity =>
            {
                //table structure of EmployeeMaster
                entity.HasKey(e => e.EmpCode).HasName("p_employee_master");

                entity.ToTable("employee_master");

                entity.HasIndex(e => new { e.StatusId, e.EmpCode }, "IDX$$_00010041");

                entity.HasIndex(e => new { e.EmpCode, e.StatusId }, "IDX$$_00010047");

                entity.HasIndex(e => new { e.EmpCode, e.FirmId, e.DepartmentId, e.DesignationId, e.PostId }, "I_EMPLOYEE_MASTER1");

                entity.HasIndex(e => e.BranchId, "I_EMPLOYEE_MASTER_10");

                entity.HasIndex(e => e.DesignationId, "I_EMPLOYEE_MASTER_5");

                entity.HasIndex(e => e.DepartmentId, "I_EMPLOYEE_MASTER_7");

                entity.HasIndex(e => e.StatusId, "I_EMPLOYEE_MASTER_9");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(10)
                    .ValueGeneratedNever()
                    .HasColumnName("emp_code");
                entity.Property(e => e.AccessId)
                    .HasPrecision(4)
                    .HasColumnName("access_id");
                entity.Property(e => e.BasicDt)
                    .HasColumnType("DATE")
                    .HasColumnName("basic_dt");
                entity.Property(e => e.BasicPay)
                    .HasColumnType("NUMBER(9,2)")
                    .HasColumnName("basic_pay");
                entity.Property(e => e.BlockId)
                    .HasPrecision(3)
                    .HasColumnName("block_id");
                entity.Property(e => e.BondFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("bond_flag");
                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("branch_id");
                entity.Property(e => e.Category)
                    .HasPrecision(3)
                    .HasColumnName("category");
                entity.Property(e => e.DaFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("da_flag");
                entity.Property(e => e.DepartmentId)
                    .HasPrecision(4)
                    .HasColumnName("department_id");
                entity.Property(e => e.DesignationId)
                    .HasPrecision(3)
                    .HasColumnName("designation_id");
                entity.Property(e => e.EmpName)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("emp_name");
                entity.Property(e => e.EmpType)
                    .HasPrecision(1)
                    .HasColumnName("emp_type");
                entity.Property(e => e.EsiFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("esi_flag");
                entity.Property(e => e.FirmId)
                    .HasPrecision(2)
                    .HasColumnName("firm_id");
                entity.Property(e => e.GradeId)
                    .HasPrecision(2)
                    .HasColumnName("grade_id");
                entity.Property(e => e.GratiFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("grati_flag");
                entity.Property(e => e.JoinDt)
                    .HasColumnType("DATE")
                    .HasColumnName("join_dt");
                entity.Property(e => e.MediclaimFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("mediclaim_flag");
                entity.Property(e => e.PaidAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("paid_amt");
                entity.Property(e => e.Password)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasDefaultValueSql("null\n")
                    .HasColumnName("password");
                entity.Property(e => e.PfFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("pf_flag");
                entity.Property(e => e.PostId)
                    .HasPrecision(4)
                    .HasColumnName("post_id");
                entity.Property(e => e.Rejoining)
                    .HasPrecision(1)
                    .HasColumnName("rejoining");
                entity.Property(e => e.SecurityDep)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("security_dep");
                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .HasColumnName("shift_id");
                entity.Property(e => e.StampPaper)
                    .HasPrecision(1)
                    .HasColumnName("stamp_paper");
                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("status_id");
                entity.Property(e => e.TaxFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("tax_flag");
            });



            




            modelBuilder.Entity<BranchMailDatum>(entity =>
            {
                //table structure of BranchMailDatum
                entity.HasNoKey();

                entity.ToTable("branch_mail_data");

                entity.HasIndex(e => e.BranchId, "UN_BRANCH_ID_MAIL")
                    .IsUnique();

                entity.Property(e => e.BrachMail)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("brach_mail");

                entity.Property(e => e.BranchId)
                    .HasColumnType("NUMBER")
                    .HasColumnName("branch_id");
            });

           

            modelBuilder.Entity<StandinginstMst>(entity =>
            {
                //table structure of StandinginstMst
                //entity.HasNoKey();
                entity.HasKey(e => e.TddocId);

                entity.ToTable("standinginst_mst");

                entity.Property(e => e.Amount)
                    .HasPrecision(10)
                    .HasColumnName("amount");

                entity.Property(e => e.Branchid)
                    .HasPrecision(4)
                    .HasColumnName("branchid");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.Frmdate)
                    .HasColumnType("DATE")
                    .HasColumnName("frmdate");

                entity.Property(e => e.Processdate)
                    .HasColumnType("DATE")
                    .HasColumnName("processdate");

                entity.Property(e => e.SddocId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("sddoc_id");

                entity.Property(e => e.StandDt)
                    .HasColumnType("DATE")
                    .HasColumnName("stand_dt");

                entity.Property(e => e.Status)
                    .HasPrecision(4)
                    .HasColumnName("status");

                entity.Property(e => e.Tdate)
                    .HasColumnType("DATE")
                    .HasColumnName("tdate");

                entity.Property(e => e.TddocId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("tddoc_id");

                entity.Property(e => e.Totaltfr)
                    .HasColumnType("NUMBER(16,2)")
                    .HasColumnName("totaltfr");

                entity.Property(e => e.TrId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("tr_id");

                entity.Property(e => e.TrModid)
                    .HasPrecision(3)
                    .HasColumnName("tr_modid");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("tra_dt");

                entity.Property(e => e.Userid)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("userid");

                entity.Property(e => e.ModifyStatus)
                     .HasPrecision(2)
                     .HasColumnName("modify_status");
            });

           

            modelBuilder.Entity<TblStandingMakercheck>(entity =>
            {
                //table structure of TblStandingMakercheck//
                // entity.HasNoKey();

                entity.HasKey(e => new { e.DocId, e.TrId, e.Amount, e.StandDt, e.Ref_Id });

                entity.ToTable("tbl_standing_makercheck");

                entity.Property(e => e.Amount)
                    .HasPrecision(10)
                    .HasColumnName("amount");
                entity.Property(e => e.Ref_Id)
                    .HasPrecision(10)
                    .HasColumnName("ref_id");
                entity.Property(e => e.CTradt)
                    .HasColumnType("DATE")
                    .HasColumnName("c_tradt");

                entity.Property(e => e.CUserid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("c_userid");

                entity.Property(e => e.ChangedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("changed_dt");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.Descr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("descr");

                entity.Property(e => e.DocId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("doc_id")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Fromdate)
                    .HasColumnType("DATE")
                    .HasColumnName("fromdate");

                entity.Property(e => e.MTradt)
                    .HasColumnType("DATE")
                    .HasColumnName("m_tradt");

                entity.Property(e => e.MUserid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("m_userid");

                entity.Property(e => e.RUserid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("r_userid");

                entity.Property(e => e.RejectDt)
                    .HasColumnType("DATE")
                    .HasColumnName("reject_dt");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("remarks");

                entity.Property(e => e.StandDt)
                    .HasColumnType("DATE")
                    .HasColumnName("stand_dt");

                entity.Property(e => e.Status)
                    .HasColumnType("NUMBER")
                    .HasColumnName("status");

                entity.Property(e => e.ToBranch)
                    .HasPrecision(4)
                    .HasColumnName("to_branch");
                entity.Property(e => e.BranchId)
                 .HasPrecision(4)
                 .HasColumnName("branch_id");


                entity.Property(e => e.Todate)
                    .HasColumnType("DATE")
                    .HasColumnName("todate");

                entity.Property(e => e.TrId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("tr_id");

                entity.Property(e => e.TrModid)
                    .HasPrecision(3)
                    .HasColumnName("tr_modid");

                entity.Property(e => e.Userid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("userid");
                entity.Property(e => e.NoOccurance)
                    .HasPrecision(3)
                    .HasColumnName("no_occurance");
            });

          

            modelBuilder.Entity<StandinginstMstHistoryNew>(entity =>
            {
                //table structure of StandinginstMstHistoryNew//
                entity.HasKey(e => new { e.TddocId, e.SddocId, e.TrId });

                entity.ToTable("standinginst_mst_history_new");

                entity.Property(e => e.Amount)
                    .HasPrecision(10)
                    .HasColumnName("amount");

                entity.Property(e => e.Branchid)
                    .HasPrecision(4)
                    .HasColumnName("branchid");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.DeletedBy)
                    .HasPrecision(10)
                    .HasColumnName("deleted_by");

                entity.Property(e => e.Frmdate)
                    .HasColumnType("DATE")
                    .HasColumnName("frmdate");

                entity.Property(e => e.Processdate)
                    .HasColumnType("DATE")
                    .HasColumnName("processdate");

                entity.Property(e => e.SddocId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("sddoc_id");

                entity.Property(e => e.StandDt)
                    .HasColumnType("DATE")
                    .HasColumnName("stand_dt");

                entity.Property(e => e.Status)
                    .HasPrecision(4)
                    .HasColumnName("status");

                entity.Property(e => e.Tdate)
                    .HasColumnType("DATE")
                    .HasColumnName("tdate");

                entity.Property(e => e.TddocId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("tddoc_id");

                entity.Property(e => e.Totaltfr)
                    .HasColumnType("NUMBER(16,2)")
                    .HasColumnName("totaltfr");

                entity.Property(e => e.TrId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("tr_id");

                entity.Property(e => e.TrModid)
                    .HasPrecision(3)
                    .HasColumnName("tr_modid");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("tra_dt");

                entity.Property(e => e.Userid)
                    .HasMaxLength(75)
                    .IsUnicode(false)
                    .HasColumnName("userid");
            });

           


            modelBuilder.Entity<TblStandingMakercheckHi>(entity =>
            {
                //table structure of TblStandingMakercheckHi

                entity.HasKey(e => new { e.DocId, e.TrId, e.Amount, e.StandDt });

                entity.ToTable("tbl_standing_makercheck_his");

                entity.Property(e => e.Amount)
                    .HasPrecision(10)
                    .HasColumnName("amount");

                entity.Property(e => e.CTradt)
                    .HasColumnType("DATE")
                    .HasColumnName("c_tradt");

                entity.Property(e => e.CUserid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("c_userid");

                entity.Property(e => e.ChangedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("changed_dt");

                entity.Property(e => e.CustId)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("cust_id");

                entity.Property(e => e.Descr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("descr");

                entity.Property(e => e.DocId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("doc_id")
                    .HasDefaultValue("0");

                entity.Property(e => e.Fromdate)
                    .HasColumnType("DATE")
                    .HasColumnName("fromdate");

                entity.Property(e => e.MTradt)
                    .HasColumnType("DATE")
                    .HasColumnName("m_tradt");

                entity.Property(e => e.MUserid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("m_userid");

                entity.Property(e => e.RUserid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("r_userid");

                entity.Property(e => e.RejectDt)
                    .HasColumnType("DATE")
                    .HasColumnName("reject_dt");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("remarks");

                entity.Property(e => e.StandDt)
                    .HasColumnType("DATE")
                    .HasColumnName("stand_dt");

                entity.Property(e => e.Status)
                    .HasColumnType("NUMBER")
                    .HasColumnName("status");

                entity.Property(e => e.ToBranch)
                    .HasPrecision(4)
                    .HasColumnName("to_branch");

                entity.Property(e => e.Todate)
                    .HasColumnType("DATE")
                    .HasColumnName("todate");

                entity.Property(e => e.TrId)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("tr_id");

                entity.Property(e => e.TrModid)
                    .HasPrecision(3)
                    .HasColumnName("tr_modid");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("tra_dt");
            });

            modelBuilder.HasSequence("ACC_SEQ").IsCyclic();

            modelBuilder.HasSequence("CIRCULAR_SEQ").IsCyclic();

            modelBuilder.HasSequence("CLIENT_SEQ");

            modelBuilder.HasSequence("COLL_SEQ").IsCyclic();

            modelBuilder.HasSequence("CUST_CODE");

            modelBuilder.HasSequence("CUST_ID_INR");

            modelBuilder.HasSequence("DEBALLOTNO_SEQ");

            modelBuilder.HasSequence("DOOSTEP_CUSTID");

            modelBuilder.HasSequence("DOOSTEP_REQID");

            modelBuilder.HasSequence("EMAIL_SEQ");

            modelBuilder.HasSequence("J_LEAVE");

            modelBuilder.HasSequence("MAIL_CALENDAR_SEQUENCE").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQ").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQ_TEMP").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQUENCE").IsCyclic();

            modelBuilder.HasSequence("MICROSOFTSEQDTPROPERTIES");

            modelBuilder.HasSequence("ONE_SEQ");

            modelBuilder.HasSequence("ORACLESEQCOUNT");

            modelBuilder.HasSequence("PLEDGE_SEQ").IsCyclic();

            modelBuilder.HasSequence("PLSQL_PROFILER_RUNNUMBER");

            modelBuilder.HasSequence("PRECLOSURESERIES");

            modelBuilder.HasSequence("REGISTER_SEQ");

            modelBuilder.HasSequence("RENT_TDS_CERTIFICATE").IsCyclic();

            modelBuilder.HasSequence("REP_SEQ").IsCyclic();

            modelBuilder.HasSequence("SECURITY_MEM").IsCyclic();

            modelBuilder.HasSequence("SEQ_BUG_LOG_ID");

            modelBuilder.HasSequence("SEQ_BUG_TRACK_ID");

            modelBuilder.HasSequence("SEQ_BUG_TRACKING");

            modelBuilder.HasSequence("SEQ_CASH_P");

            modelBuilder.HasSequence("SEQ_CRB_APPID");

            modelBuilder.HasSequence("SEQ_CRB_ID");

            modelBuilder.HasSequence("SEQ_CRB_RECCOMID");

            modelBuilder.HasSequence("SEQ_D_A");

            modelBuilder.HasSequence("SEQ_DAILY_WORK_TRACK");

            modelBuilder.HasSequence("SEQ_DELAY_ID");

            modelBuilder.HasSequence("SEQ_ENQUIRY_ID");

            modelBuilder.HasSequence("SEQ_FEEDBACK_ID");

            modelBuilder.HasSequence("SEQ_FUND");

            modelBuilder.HasSequence("SEQ_INSU_COM_ID");

            modelBuilder.HasSequence("SEQ_IP_ID");

            modelBuilder.HasSequence("SEQ_ITEM_ID");

            modelBuilder.HasSequence("SEQ_ITPROJECT_ERRORID");

            modelBuilder.HasSequence("SEQ_NEW_FA");

            modelBuilder.HasSequence("SEQ_POLU_ID");

            modelBuilder.HasSequence("SEQ_PROJECT_ID");

            modelBuilder.HasSequence("SEQ_PWA_ID");

            modelBuilder.HasSequence("SEQ_QUESTION_ID");

            modelBuilder.HasSequence("SEQ_RENT_AGREE");

            modelBuilder.HasSequence("SEQ_SERVICE_DOC");

            modelBuilder.HasSequence("SEQ_SERVICE_ID");

            modelBuilder.HasSequence("SEQ_SUB_TASK");

            modelBuilder.HasSequence("SEQ_TRACKER_ID");

            modelBuilder.HasSequence("SEQ_TRANSACTION_ID");

            modelBuilder.HasSequence("SEQ_TSK");

            modelBuilder.HasSequence("SEQ_UNIQ_ID");

            modelBuilder.HasSequence("SEQ1").IsCyclic();

            modelBuilder.HasSequence("TDS_CERTIFICATE").IsCyclic();

            modelBuilder.HasSequence("TEMP_SEQ");

            modelBuilder.HasSequence("TESTSEQ");

            modelBuilder.HasSequence("TRUSTEESERIES");

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
